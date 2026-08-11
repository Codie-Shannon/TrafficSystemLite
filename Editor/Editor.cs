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

            if (!node.IsValid(out var message))
                EditorGUILayout.HelpBox(message, MessageType.Error);
            else
                EditorGUILayout.HelpBox("Route node is valid.", MessageType.Info);

            EditorGUILayout.Space();

            if (GUILayout.Button("Create linked next node"))
            {
                var go = new GameObject("Route Node");
                Undo.RegisterCreatedObjectUndo(go, "Create Route Node");
                go.transform.position = node.transform.position + Vector3.forward * 8f;

                var next = go.AddComponent<RouteNode>();
                Undo.RecordObject(node, "Link Route Node");
                node.Next.Add(next);
                EditorUtility.SetDirty(node);

                Selection.activeGameObject = go;
            }
        }
    }

    [CustomEditor(typeof(IntersectionGate))]
    public sealed class IntersectionGateEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var gate = (IntersectionGate)target;

            EditorGUILayout.HelpBox(
                $"Runtime occupancy: {gate.Occupancy}/{gate.Capacity}",
                MessageType.Info);
        }
    }

    public static class TrafficDemoFactory
    {
        [MenuItem("Tools/Codie Shannon/Traffic System Lite/Create Synthetic Demo")]
        public static void CreateSyntheticDemo()
        {
            var root = new GameObject("Traffic System Lite Demo");
            Undo.RegisterCreatedObjectUndo(root, "Create Traffic Demo");

            RouteNode previous = null;

            for (var i = 0; i < 5; i++)
            {
                var nodeObject = new GameObject($"Route Node {i + 1}");
                Undo.RegisterCreatedObjectUndo(nodeObject, "Create Route Node");
                nodeObject.transform.SetParent(root.transform, false);
                nodeObject.transform.localPosition = new Vector3(0f, 0f, i * 8f);

                var node = nodeObject.AddComponent<RouteNode>();

                if (previous != null)
                {
                    Undo.RecordObject(previous, "Link Route Nodes");
                    previous.Next.Add(node);
                    EditorUtility.SetDirty(previous);
                }

                previous = node;
            }

            var intersectionObject = new GameObject("Intersection Gate");
            Undo.RegisterCreatedObjectUndo(
                intersectionObject,
                "Create Intersection Gate");
            intersectionObject.transform.SetParent(root.transform, false);
            intersectionObject.transform.localPosition = new Vector3(0f, 0f, 16f);

            var gate = intersectionObject.AddComponent<IntersectionGate>();
            var middle = root.transform.GetChild(2).GetComponent<RouteNode>();

            Undo.RecordObject(middle, "Assign Intersection Gate");
            middle.Intersection = gate;
            EditorUtility.SetDirty(middle);

            Selection.activeGameObject = root;
        }
    }
}
