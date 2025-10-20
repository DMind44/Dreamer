using UnityEditor;
using UnityEngine;

namespace Puzzles
{
    [CreateAssetMenu(fileName = "New Puzzle", menuName = "ScriptableObjects/PuzzleData", order = 0)]
    public class PuzzleData : ScriptableObject
    {
        
    }

    public class PuzzlePiece : MonoBehaviour
    {
        
    }

    [CustomEditor(typeof(PuzzlePiece))]
    public class PuzzleEditor : Editor
    {
        public override void OnInspectorGUI()
        {
        }
    }

}