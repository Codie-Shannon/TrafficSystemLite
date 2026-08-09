using UnityEditor;
using UnityEngine;

namespace CodieShannon.TrafficSystemLite.Editor
{
    [CustomEditor(typeof(RouteNode))]
    public sealed class RouteNodeEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var node = (RouteNode)target;
            if (!node.IsValid(out var message)) EditorGUILayout.HelpBox(message, MessageType.Error);
            else EditorGUILayout.HelpBox("Route node is valid.", MessageType.Info);
        }
    }
}
