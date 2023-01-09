using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [HideInInspector] public PlayerController controller;

    [Header("Bones")]
    [SerializeField] private Transform spine1;
    [SerializeField] private Transform spine2;
    [SerializeField] private Transform head;

    [Header("Angles")]
    [SerializeField] private Vector2 spine1AngleOpening;
    [SerializeField] private Vector2 spine2AngleOpening;
    [SerializeField] private Vector2 headAngleOpening;
    [SerializeField] private Vector2 angleActivation;

    private Animator animator;

    private void Awake()
    {
        TryGetComponent(out animator);
    }

    // Update is called once per frame
    void Update()
    {
        SetBonesAnglesAndCharRotation();
    }

    private void FixedUpdate()
    {
        animator.SetFloat("vertical", controller.Rigidbody2D().velocity.y);
    }

    private void SetBonesAnglesAndCharRotation()
    {
        float lerpAngle;

        if (controller.FacingRight)
        {
            if (controller.mousePointerAngle < angleActivation.x || controller.mousePointerAngle > angleActivation.y)
            {
                FlipPlayer(false);
            }
        }

        else
        {
            if (controller.mousePointerAngle < 90 - (angleActivation.y - 90) && controller.mousePointerAngle > -90 + (-90 - angleActivation.x))
            {
                FlipPlayer(true);
            }
        }

        if (controller.FacingRight)
        {
            //||
            lerpAngle = (controller.mousePointerAngle - angleActivation.x) / (angleActivation.y - angleActivation.x);

            spine1.localEulerAngles = new Vector3(0, 0, Mathf.Lerp(90 + spine1AngleOpening.x, 90 + spine1AngleOpening.y, lerpAngle));
            spine2.localEulerAngles = new Vector3(0, 0, Mathf.Lerp(spine2AngleOpening.x, spine2AngleOpening.y, lerpAngle));
            head.localEulerAngles = new Vector3(0, 0, Mathf.Lerp(headAngleOpening.x, headAngleOpening.y, lerpAngle));
        }
        else
        {
            var maxAngleUpward = 90 - (angleActivation.y - 90);
            var maxAngleDownward = -90 + (-90 - angleActivation.x);

            float spine1Angle;
            float spine2Angle;
            float headAngle;

            if (controller.mousePointerAngle > 0)
            {
                lerpAngle = (180 - controller.mousePointerAngle) / (180 - maxAngleUpward);

                spine1Angle = Mathf.Lerp(90 + (spine1AngleOpening.y + spine1AngleOpening.x) / 2, 90 + spine1AngleOpening.y, lerpAngle);
                spine2Angle = Mathf.Lerp((spine2AngleOpening.y + spine2AngleOpening.x) / 2, spine2AngleOpening.y, lerpAngle);
                headAngle = Mathf.Lerp((headAngleOpening.y + headAngleOpening.x) / 2, headAngleOpening.y, lerpAngle);
            }

            else
            {
                lerpAngle = (180 + controller.mousePointerAngle) / (maxAngleDownward + 180);

                spine1Angle = Mathf.Lerp(90 + spine1AngleOpening.x, 90 + (spine1AngleOpening.y + spine1AngleOpening.x) / 2, 1 - lerpAngle);
                spine2Angle = Mathf.Lerp(spine2AngleOpening.x, (spine2AngleOpening.y + spine2AngleOpening.x) / 2, 1 - lerpAngle);
                headAngle = Mathf.Lerp(headAngleOpening.x, (headAngleOpening.y + headAngleOpening.x) / 2, 1 - lerpAngle);
            }

            spine1.localEulerAngles = new Vector3(0, 0, spine1Angle);
            spine2.localEulerAngles = new Vector3(0, 0, spine2Angle);
            head.localEulerAngles = new Vector3(0, 0, headAngle);
        }
    }

    private void FlipPlayer(bool isRight)
    {
        controller.NotifyFlip(isRight);
        transform.eulerAngles = new Vector3(0, 180 - (isRight ? 180 : 0), 0);

        var currentVelocityHorizontal = controller.Rigidbody2D().velocity.x;
        animator.SetBool("backwards", currentVelocityHorizontal != 0 && (controller.FacingRight == currentVelocityHorizontal > 0));
    }

    public void TranslateHorizontalInput(float value)
    {
        var isWalkingBackwards = value != 0 && (controller.FacingRight == value > 0);

        animator.SetFloat("animSpeed", isWalkingBackwards? 1:-1);
        animator.SetFloat("horizontal", Mathf.Abs(value));
        animator.SetBool("backwards", isWalkingBackwards);
    }

    public void RevertAnimation()
    {
        animator.SetFloat("animSpeed", animator.GetFloat("animSpeed") * -1);
    }
}
