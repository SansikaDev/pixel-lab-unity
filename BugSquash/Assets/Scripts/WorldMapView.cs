using System.Collections.Generic;
using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>Visual state of a level node on the map.</summary>
    public enum MapNodeState
    {
        Locked,
        Available,
        Completed
    }

    /// <summary>
    /// One level node on the map: a colored disc plus an idle-animating preview of the level's boss.
    /// </summary>
    public sealed class MapNode
    {
        private readonly SpriteRenderer fill;
        private readonly GameObject bossPreview;
        private readonly SpriteRenderer[] previewRenderers;
        private readonly Color[] previewColors;
        private readonly CharacterRig bossRig;
        private readonly bool flickers;

        /// <summary>World position of the node.</summary>
        public Vector2 Position { get; }

        internal MapNode(Vector2 position, SpriteRenderer fill, GameObject bossPreview, CharacterRig bossRig, bool flickers)
        {
            Position = position;
            this.fill = fill;
            this.bossPreview = bossPreview;
            this.bossRig = bossRig;
            this.flickers = flickers;
            previewRenderers = bossPreview.GetComponentsInChildren<SpriteRenderer>();
            previewColors = new Color[previewRenderers.Length];
            for (int i = 0; i < previewRenderers.Length; i++) previewColors[i] = previewRenderers[i].color;
        }

        /// <summary>Recolors the node and shows, silhouettes or hides the boss preview.</summary>
        public void SetState(MapNodeState state)
        {
            fill.color = state == MapNodeState.Completed ? GamePalette.Green400
                : state == MapNodeState.Available ? GamePalette.Amber400 : GamePalette.Ink500;

            bossPreview.SetActive(state != MapNodeState.Completed);
            bool locked = state == MapNodeState.Locked;
            Color silhouette = GamePalette.Ink600;
            silhouette.a = GameConstants.Map.LockedPreviewAlpha;
            for (int i = 0; i < previewRenderers.Length; i++) previewRenderers[i].color = locked ? silhouette : previewColors[i];

            if (flickers)
            {
                if (locked) bossRig.Animator.SetFlicker(null, Color.clear, Color.clear);
                else bossRig.Animator.SetFlicker(bossRig.BodyRenderer, GamePalette.Green600, GamePalette.Red500);
            }
        }
    }

    /// <summary>
    /// Builds the map's nodes, dotted trail and boss previews, and recolors trail segments.
    /// </summary>
    public sealed class WorldMapView
    {
        private const int NodeRingOrderOffset = 0;
        private const int NodeFillOrderOffset = 1;

        private readonly List<MapNode> nodes = new List<MapNode>();
        private readonly List<List<SpriteRenderer>> segments = new List<List<SpriteRenderer>>();

        /// <summary>The level nodes in order.</summary>
        public IReadOnlyList<MapNode> Nodes => nodes;

        /// <summary>Every position decorations should avoid (nodes, previews and trail dots).</summary>
        public List<Vector2> OccupiedPoints { get; } = new List<Vector2>();

        /// <summary>Computes the zig-zag position of node <paramref name="index"/> out of <paramref name="count"/>.</summary>
        public static Vector2 NodePosition(int index, int count)
        {
            float t = count > 1 ? index / (float)(count - 1) : 0.5f;
            float x = Mathf.Lerp(-GameConstants.Map.NodeHalfSpan, GameConstants.Map.NodeHalfSpan, t);
            float y = GameConstants.Map.NodeBaseY + (index % 2 == 0 ? -GameConstants.Map.NodeZigzag : GameConstants.Map.NodeZigzag);
            return new Vector2(x, y);
        }

        /// <summary>Builds all nodes and trails under <paramref name="parent"/>; boss eyes follow <paramref name="lookTarget"/>.</summary>
        public static WorldMapView Build(Transform parent, IReadOnlyList<LevelConfig> levels, Transform lookTarget)
        {
            var view = new WorldMapView();
            for (int i = 0; i < levels.Count; i++)
            {
                Vector2 position = NodePosition(i, levels.Count);
                if (i > 0) view.BuildSegment(parent, NodePosition(i - 1, levels.Count), position);
                view.nodes.Add(BuildNode(parent, position, levels[i].Boss, lookTarget));
                view.OccupiedPoints.Add(position);
                view.OccupiedPoints.Add(position + Vector2.up * GameConstants.Map.BossPreviewOffset);
            }
            return view;
        }

        /// <summary>Highlights the trail leading out of a completed level.</summary>
        public void SetSegmentHighlighted(int segmentIndex, bool highlighted)
        {
            if (segmentIndex < 0 || segmentIndex >= segments.Count) return;
            foreach (SpriteRenderer dot in segments[segmentIndex]) dot.color = highlighted ? GamePalette.Amber400 : GamePalette.Ink500;
        }

        private void BuildSegment(Transform parent, Vector2 from, Vector2 to)
        {
            var dots = new List<SpriteRenderer>();
            float length = Vector2.Distance(from, to);
            int count = Mathf.Max(1, Mathf.FloorToInt(length / GameConstants.Map.PathDotSpacing));
            float size = GameConstants.Map.PathDotSize;

            for (int i = 1; i < count; i++)
            {
                Vector2 point = Vector2.Lerp(from, to, i / (float)count);
                dots.Add(CreateDisc(parent, "TrailDot", point, size, GamePalette.Ink500, GameConstants.Sorting.MapPath));
                OccupiedPoints.Add(point);
            }
            segments.Add(dots);
        }

        private static MapNode BuildNode(Transform parent, Vector2 position, BossDefinition boss, Transform lookTarget)
        {
            float size = GameConstants.Map.NodeSize;
            CreateDisc(parent, "NodeRing", position, size * GameConstants.Map.NodeRingScale, GamePalette.Ink700, GameConstants.Sorting.MapNodes + NodeRingOrderOffset);
            SpriteRenderer fill = CreateDisc(parent, "Node", position, size, GamePalette.Ink500, GameConstants.Sorting.MapNodes + NodeFillOrderOffset);

            var preview = new GameObject($"Preview_{boss.Appearance}");
            preview.transform.SetParent(parent, false);
            preview.transform.localPosition = position + Vector2.up * GameConstants.Map.BossPreviewOffset;
            float scale = GameConstants.Map.BossPreviewScale;
            preview.transform.localScale = new Vector3(scale, scale, 1f);

            CharacterRig rig = BossVisuals.Build(preview, boss.Appearance, GameConstants.Sorting.Boss);
            rig.Eyes.LookAt(lookTarget);
            return new MapNode(position, fill, preview, rig, boss.Appearance == BossAppearance.FlakyTest);
        }

        private static SpriteRenderer CreateDisc(Transform parent, string name, Vector2 position, float size, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = new Vector3(size, size, 1f);

            var spriteRenderer = go.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = SpriteFactory.Circle;
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = order;
            return spriteRenderer;
        }
    }
}
