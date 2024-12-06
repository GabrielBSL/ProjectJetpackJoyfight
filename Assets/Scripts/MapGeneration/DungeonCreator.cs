using Main.MapGeneration.Graph;
using Main.MapGeneration.Manager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Main.MapGeneration
{
    public class DungeonCreator : MonoBehaviour
    {
        [SerializeField] private DungeonGraph dungeonGraph;

        // Start is called before the first frame update
        void Start()
        {
            ConnectionPositionFinder.CreateConnections(dungeonGraph);
            bool breakWasSuccessful =  GraphSubdivider.BreakGraphIntoSubgraphs(dungeonGraph);

            if(breakWasSuccessful)
            {
                Debug.Log("Ready to build");
            }
        }
    }
}