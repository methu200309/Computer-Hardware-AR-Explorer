
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Graphic))]
public class UIGradient : BaseMeshEffect
{
    public Color topColor = new Color32(18, 77, 128, 255);
    public Color bottomColor = new Color32(6, 24, 45, 255);

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || vh.currentVertCount == 0)
            return;

        UIVertex vertex = new UIVertex();

        float minY = float.MaxValue;
        float maxY = float.MinValue;

        for (int i = 0; i < vh.currentVertCount; i++)
        {
            vh.PopulateUIVertex(ref vertex, i);
            minY = Mathf.Min(minY, vertex.position.y);
            maxY = Mathf.Max(maxY, vertex.position.y);
        }

        float height = Mathf.Max(0.0001f, maxY - minY);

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

            vertex.color = new Color(
                vertex.color.r * gradientColor.r,
                vertex.color.g * gradientColor.g,
                vertex.color.b * gradientColor.b,
                vertex.color.a * gradientColor.a
            );

            vh.SetUIVertex(vertex, i);
        }
    }
}
