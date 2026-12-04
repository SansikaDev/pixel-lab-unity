namespace BugSquash.Core
{
    /// <summary>
    /// The story campaign: five SDLC-phase levels, each with two waves, a boss and dialogue.
    /// Edit this file to rebalance levels or rewrite the story.
    /// </summary>
    public static class LevelCatalog
    {
        /// <summary>Builds the default five-level campaign.</summary>
        public static LevelConfig[] CreateDefaultLevels()
        {
            return new[] { Requirements(), Design(), Implementation(), Testing(), Deployment() };
        }

        private static LevelConfig Requirements()
        {
            return new LevelConfig(1, "Requirements", "Pin down what to build before it builds itself.",
                new[]
                {
                    new WaveConfig("Kickoff", normalCount: 5, fastCount: 0, tankCount: 0, spawnInterval: 1.0f, speedMultiplier: 1.0f),
                    new WaveConfig("Stakeholder Feedback", normalCount: 7, fastCount: 2, tankCount: 0, spawnInterval: 0.9f, speedMultiplier: 1.0f),
                },
                new BossDefinition("Scope Creep", "The Ever-Growing Backlog", BossAppearance.ScopeCreep,
                    maxHealth: 24, speed: 1.1f, size: 1.7f, points: 200, contactDamage: 15,
                    attacks: new[] { BossAttackType.Summon, BossAttackType.RadialBurst }, attackInterval: 2.6f, enrageHealthFraction: 0.5f),
                Lines(N("Day 1 of Project Phoenix. The backlog is empty. For now."),
                      H("Fresh repo, clean slate. What could possibly go wrong?"),
                      N("Something is crawling out of the requirements doc...")),
                Lines(B("Just ONE more small feature. And another. And another!"),
                      H("That's not how sprints work!"),
                      B("Every feature you accept makes me stronger!")),
                Lines(B("But... the stakeholders... wanted... everything..."),
                      H("Requirements locked. Signed. Versioned."),
                      N("Phase complete. The design whiteboard awaits.")));
        }

        private static LevelConfig Design()
        {
            return new LevelConfig(2, "Design", "Untangle the architecture before anyone codes it.",
                new[]
                {
                    new WaveConfig("Whiteboard", normalCount: 6, fastCount: 3, tankCount: 0, spawnInterval: 0.9f, speedMultiplier: 1.05f),
                    new WaveConfig("Bikeshedding", normalCount: 8, fastCount: 3, tankCount: 1, spawnInterval: 0.85f, speedMultiplier: 1.05f),
                },
                new BossDefinition("Spaghetti Architect", "Weaver of Tangled Diagrams", BossAppearance.SpaghettiArchitect,
                    maxHealth: 34, speed: 1.3f, size: 1.6f, points: 300, contactDamage: 15,
                    attacks: new[] { BossAttackType.AimedVolley, BossAttackType.RadialBurst, BossAttackType.Charge }, attackInterval: 2.4f, enrageHealthFraction: 0.5f),
                Lines(N("The whiteboard is covered in boxes and arrows. Mostly arrows."),
                      H("Why does every module depend on every other module?")),
                Lines(B("Behold my architecture! Everything calls everything!"),
                      H("That's a dependency graph, not a design."),
                      B("Then untangle THIS!")),
                Lines(B("My beautiful... circular imports..."),
                      H("Separation of concerns. Look it up."),
                      N("With a clean design, it is time to write the code.")));
        }

        private static LevelConfig Implementation()
        {
            return new LevelConfig(3, "Implementation", "Ship the feature without shipping the bugs.",
                new[]
                {
                    new WaveConfig("Sprint Start", normalCount: 8, fastCount: 4, tankCount: 1, spawnInterval: 0.8f, speedMultiplier: 1.1f),
                    new WaveConfig("Crunch", normalCount: 10, fastCount: 5, tankCount: 2, spawnInterval: 0.75f, speedMultiplier: 1.1f),
                },
                new BossDefinition("Null Pointer", "The Reference to Nothing", BossAppearance.NullPointer,
                    maxHealth: 44, speed: 1.5f, size: 1.4f, points: 400, contactDamage: 20,
                    attacks: new[] { BossAttackType.Teleport, BossAttackType.AimedVolley, BossAttackType.Charge }, attackInterval: 2.2f, enrageHealthFraction: 0.5f),
                Lines(N("Crunch time. Coffee levels critical."),
                      H("It compiles. Tests will be written later. Probably.")),
                Lines(B("You forgot to check for me. Everyone forgets to check for me."),
                      H("A null pointer? In production code?"),
                      B("I am everywhere and nowhere!")),
                Lines(B("Object reference... not set to... an instance..."),
                      H("Null check added. Gotcha."),
                      N("It works on your machine. Now prove it works everywhere.")));
        }

        private static LevelConfig Testing()
        {
            return new LevelConfig(4, "Testing", "Make the build trustworthy again.",
                new[]
                {
                    new WaveConfig("Regression", normalCount: 10, fastCount: 6, tankCount: 2, spawnInterval: 0.7f, speedMultiplier: 1.15f),
                    new WaveConfig("Edge Cases", normalCount: 12, fastCount: 6, tankCount: 3, spawnInterval: 0.7f, speedMultiplier: 1.15f),
                },
                new BossDefinition("Flaky Test", "Passes Sometimes", BossAppearance.FlakyTest,
                    maxHealth: 54, speed: 1.4f, size: 1.5f, points: 500, contactDamage: 20,
                    attacks: new[] { BossAttackType.Teleport, BossAttackType.RadialBurst, BossAttackType.Summon }, attackInterval: 2.1f, enrageHealthFraction: 0.5f),
                Lines(N("The CI pipeline glows red. Then green. Then red again."),
                      H("Same code, different results. That's... not great.")),
                Lines(B("Pass! Fail! Pass! Can you even tell which?"),
                      H("You're the reason nobody trusts the build."),
                      B("Rerun me and find out!")),
                Lines(B("Deterministic... at last..."),
                      H("Mocked the clock. Isolated the state. Fixed."),
                      N("All checks green. One last step: the release.")));
        }

        private static LevelConfig Deployment()
        {
            return new LevelConfig(5, "Deployment", "Get Project Phoenix to production.",
                new[]
                {
                    new WaveConfig("Release Candidate", normalCount: 12, fastCount: 8, tankCount: 3, spawnInterval: 0.65f, speedMultiplier: 1.2f),
                    new WaveConfig("Friday Deploy", normalCount: 14, fastCount: 9, tankCount: 5, spawnInterval: 0.6f, speedMultiplier: 1.2f),
                },
                new BossDefinition("Merge Conflict", "Guardian of the Main Branch", BossAppearance.MergeConflict,
                    maxHealth: 70, speed: 1.6f, size: 1.8f, points: 800, contactDamage: 25,
                    attacks: new[] { BossAttackType.Charge, BossAttackType.RadialBurst, BossAttackType.AimedVolley, BossAttackType.Summon },
                    attackInterval: 1.9f, enrageHealthFraction: 0.5f),
                Lines(N("Friday, 4:55 PM. Someone suggests deploying now."),
                      H("What's the worst that could happen?")),
                Lines(B("<<<<<<< HEAD. You shall not merge!"),
                      H("Two branches, one truth. Let's resolve this."),
                      B(">>>>>>> Bring it on!")),
                Lines(B("Conflict... resolved..."),
                      H("Merged, tagged, deployed. Project Phoenix is live!"),
                      N("Sprint complete. The bugs are squashed. Go home, Dev.")));
        }

        private static DialogueLine[] Lines(params DialogueLine[] lines) => lines;
        private static DialogueLine N(string text) => new DialogueLine(Speaker.Narrator, text);
        private static DialogueLine H(string text) => new DialogueLine(Speaker.Hero, text);
        private static DialogueLine B(string text) => new DialogueLine(Speaker.Boss, text);
    }
}
