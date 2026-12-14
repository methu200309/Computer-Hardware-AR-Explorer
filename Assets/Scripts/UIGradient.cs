using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Graphic))]
public class UIGradient : BaseMeshEffect
{
    public Color topColor = new Color32(73, 211, 247, 255);
    public Color bottomColor = new Color32(8, 121, 178, 255);

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || vh.currentVertCount == 0)
            return;

        UIVertex vertex = new UIVertex();

        float minY = float.MaxValue;
        float maxY = float.MinValue;

        // Find the top and bottom positions
        for (int i = 0; i < vh.currentVertCount; i++)
        {
            vh.PopulateUIVertex(ref vertex, i);

            minY = Mathf.Min(minY, vertex.position.y);
            maxY = Mathf.Max(maxY, vertex.position.y);
        }

        float height = Mathf.Max(0.0001f, maxY - minY);

        // Apply gradient to UI vertices
        for (int i = 0; i < vh.currentVertCount; i++)
        {
            vh.PopulateUIVertex(ref vertex, i);

            float t = Mathf.Clamp01(
                (vertex.position.y - minY) / height
            );

            Color gradientColor = Color.Lerp(
                bottomColor,
                topColor,
                t
            );

            vertex.color = gradientColor;

            vh.SetUIVertex(vertex, i);
        }
    }

    // Update the UI when colors change
    public void SetGradient(Color top, Color bottom)
    {
        topColor = top;
        bottomColor = bottom;

        if (graphic != null)
        {
            graphic.SetVerticesDirty();
        }
    }

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();

        if (graphic != null)
        {
            graphic.SetVerticesDirty();
        }
    }
#endif
}
