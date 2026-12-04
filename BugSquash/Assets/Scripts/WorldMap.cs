using System;
using System.Collections.Generic;
using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// The level-select map: Dev walks between level nodes, chosen with the arrow keys, the mouse or the d-pad.
    /// Raises <see cref="LevelChosen"/> when the player confirms an unlocked level.
    /// </summary>
    public sealed class WorldMap : MonoBehaviour
    {
        private Camera viewCamera;
        private WorldMapView view;
        private Transform hero;
        private CharacterEyes heroEyes;
        private Transform selectionRing;
        private LevelProgress progress;
        private bool heroPlaced;
        private int shownFrame = -1;

        /// <summary>Raised with the zero-based index of the level the player wants to play.</summary>
        public event Action<int> LevelChosen;

        /// <summary>Zero-based index of the selected node.</summary>
        public int SelectedIndex { get; private set; }

        /// <summary>Number of level nodes.</summary>
        public int NodeCount => view != null ? view.Nodes.Count : 0;

        /// <summary>Builds the map once at startup. The map starts hidden.</summary>
        public void Build(Camera cameraForPicking, IReadOnlyList<LevelConfig> levels)
        {
            viewCamera = cameraForPicking;
            hero = BuildHero();
            selectionRing = BuildSelectionRing();
            view = WorldMapView.Build(transform, levels, hero);

            foreach (ParallaxLayer layer in MapBackdrop.Build(transform, view.OccupiedPoints)) layer.SetFollow(hero);
            gameObject.SetActive(false);
        }

        /// <summary>World position of a level node.</summary>
        public Vector2 NodePosition(int index) => view.Nodes[index].Position;

        /// <summary>Recolors nodes from <paramref name="levelProgress"/> and selects <paramref name="focusIndex"/> (clamped to unlocked levels).</summary>
        public void Refresh(LevelProgress levelProgress, int focusIndex)
        {
            progress = levelProgress;
            for (int i = 0; i < view.Nodes.Count; i++)
            {
                MapNodeState state = progress.IsCompleted(i) ? MapNodeState.Completed
                    : progress.IsUnlocked(i) ? MapNodeState.Available : MapNodeState.Locked;
                view.Nodes[i].SetState(state);
                view.SetSegmentHighlighted(i, progress.IsCompleted(i));
            }

            Select(focusIndex);
            if (!heroPlaced) PlaceHeroAt(SelectedIndex);
        }

        /// <summary>Shows or hides the whole map.</summary>
        public void SetVisible(bool visible)
        {
            if (visible && !gameObject.activeSelf) shownFrame = Time.frameCount;
            gameObject.SetActive(visible);
        }

        /// <summary>Confirms the currently selected level.</summary>
        public void ConfirmSelection()
        {
            if (progress == null || !progress.IsUnlocked(SelectedIndex)) return;
            GameFeedback.Play(SoundId.UiConfirm);
            LevelChosen?.Invoke(SelectedIndex);
        }

        private void Update()
        {
            if (progress == null || Time.frameCount == shownFrame) return;

            int step = InputReader.NavigateHorizontal;
            if (step != 0) SelectWithFeedback(SelectedIndex + step);
            if (InputReader.ConfirmPressed) ConfirmSelection();
            else if (InputReader.PointerPressed) HandlePointer();

            WalkHero(Time.deltaTime);
            PulseSelectionRing();
        }

        private void SelectWithFeedback(int index)
        {
            int previous = SelectedIndex;
            Select(index);
            if (SelectedIndex != previous) GameFeedback.Play(SoundId.UiMove);
        }

        private void Select(int index)
        {
            int maxIndex = progress != null ? progress.UnlockedCount - 1 : 0;
            SelectedIndex = Mathf.Clamp(index, 0, Mathf.Max(0, maxIndex));
            selectionRing.localPosition = NodePosition(SelectedIndex);
        }

        private void HandlePointer()
        {
            Vector3 screen = InputReader.PointerScreenPosition;
            screen.z = -viewCamera.transform.position.z;
            Vector2 world = viewCamera.ScreenToWorldPoint(screen);

            for (int i = 0; i < view.Nodes.Count; i++)
            {
                if (Vector2.Distance(world, view.Nodes[i].Position) > GameConstants.Map.NodeHitRadius) continue;
                if (!progress.IsUnlocked(i)) return;
                if (i == SelectedIndex) ConfirmSelection();
                else SelectWithFeedback(i);
                return;
            }
        }

        private void WalkHero(float deltaTime)
        {
            Vector2 goal = HeroSpot(SelectedIndex);
            Vector2 current = hero.localPosition;
            Vector2 next = Vector2.MoveTowards(current, goal, GameConstants.Map.HeroSpeed * deltaTime);
            hero.localPosition = next;

            Vector2 heading = goal - current;
            heroEyes.SetLookDirection(heading.sqrMagnitude > GameConstants.Map.ArrivalDistance ? heading : Vector2.down);
        }

        private void PulseSelectionRing()
        {
            float pulse = 1f + Mathf.Sin(Time.time * GameConstants.Map.RingPulseSpeed) * GameConstants.Map.RingPulseAmount;
            float size = GameConstants.Map.NodeSize * GameConstants.Map.NodeRingScale * GameConstants.Map.SelectionRingScale * pulse;
            selectionRing.localScale = new Vector3(size, size, 1f);
        }

        private void PlaceHeroAt(int index)
        {
            hero.localPosition = HeroSpot(index);
            heroPlaced = true;
        }

        private Vector2 HeroSpot(int index) => NodePosition(index) + Vector2.up * GameConstants.Map.HeroHoverOffset;

        private Transform BuildHero()
        {
            var heroObject = new GameObject("MapHero");
            heroObject.transform.SetParent(transform, false);
            float size = GameConstants.Map.HeroSize;
            heroObject.transform.localScale = new Vector3(size, size, 1f);

            CharacterRig rig = CharacterVisuals.BuildHero(heroObject, GameConstants.Sorting.Player, withBlaster: false);
            heroEyes = rig.Eyes;
            return heroObject.transform;
        }

        private Transform BuildSelectionRing()
        {
            var ring = new GameObject("SelectionRing");
            ring.transform.SetParent(transform, false);
            var spriteRenderer = ring.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = SpriteFactory.Circle;
            spriteRenderer.color = GamePalette.Amber600;
            spriteRenderer.sortingOrder = GameConstants.Sorting.MapNodes - 1;
            return ring.transform;
        }
    }
}
