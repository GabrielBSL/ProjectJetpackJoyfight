using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [HideInInspector] public PlayerController controller;

    [SerializeField] private Transform leftHandTarget;
    [SerializeField] private Transform rightHandTarget;

    [SerializeField] private Weapon weapon;

    void Start()
    {
        weapon.transform.position = controller.Shoulder();
    }

    // Update is called once per frame
    void Update()
    {
        CorrectArmsTargets();
    }

    public void InterpretWeaponShoot(bool context)
    {
        weapon.SetWeaponActivation(context);
    }

    public void SetWeaponRotation(Vector2 mousePosition)
    {
        Vector2 direction = (mousePosition - controller.Shoulder()).normalized;
        weapon.transform.eulerAngles = new Vector3(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
    }

    public void FlipWeapon(bool toRight)
    {
        weapon.transform.localScale = new Vector3(1, toRight ? 1 : -1, 1);
    }

    private void CorrectArmsTargets()
    {
        leftHandTarget.position = weapon.LeftGrip();
        rightHandTarget.position = weapon.RightGrip();
    }
}
