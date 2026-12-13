using System.Collections.Generic;
using NUnit.Framework;

namespace Stringer.Rules.Tests
{
    public class GradingRulesTests
    {
        static readonly GradingSettings S = new GradingSettings();

        static SubjectInput Subject(GradeCategory c, float value, float area, float off, float light,
            Visibility v = Visibility.Visible, SubjectRole role = SubjectRole.None, float toAnchor = 0f, float anchorToWreck = 0f) =>
            new SubjectInput { Category = c, BaseValue = value, ScreenArea = area, OffCentre = off, Light = light,
                Visibility = v, Role = role, DistanceToAnchor = toAnchor, AnchorToWreck = anchorToWreck };

        [Test]
        public void FullSampleWorkedByHand()
        {
            var input = new SampleInput { TurnSpeed = 67.5f, Phase = IncidentPhase.CopsOnScene, CameraQuality = 0.8f };
            // Victim: 10 x size 1 x centre 1 x visible 1 x (0.8 x (0.25 + 0.75 x 0.6)) = 5.6
            input.Add(Subject(GradeCategory.Tragedy, 10f, 0.2f, 0.2f, 0.6f, role: SubjectRole.Victim));
            // Wreck: 6 x (0.095 / 0.145) x 0.7 x 0.25 x (0.8 x 0.4) = 0.2201379
            input.Add(Subject(GradeCategory.Spectacle, 6f, 0.1f, 0.675f, 0.2f, Visibility.Blocked, SubjectRole.Wreck));
            var r = SampleGrader.Score(input, S);
            // (5.6 + 0.2201379) x steadiness 0.65 x freshness 0.75 = 2.8373172
            Assert.AreEqual(2.8373172f, r.Score, 1e-4f);
            Assert.AreEqual(SampleFlags.Shaky, r.Flags);
            Assert.AreEqual(5.6f, r.Tragedy, 1e-4f);
        }

        [Test]
        public void ContinuityAndCombo()
        {
            var input = new SampleInput();
            // Car seat 4 x 0.3103448 x 0.8 = 0.9931034; teddy and shoe 3 x 0.3103448 x 0.8 = 0.7448276 each; wreck 6 x 0.8 = 4.8.
            input.Add(Subject(GradeCategory.Tragedy, 4f, 0.05f, 0f, 1f, role: SubjectRole.FamilyAnchor));
            input.Add(Subject(GradeCategory.Tragedy, 3f, 0.05f, 0f, 1f, role: SubjectRole.FamilyProp, toAnchor: 2f, anchorToWreck: 5f));
            input.Add(Subject(GradeCategory.Tragedy, 3f, 0.05f, 0f, 1f, role: SubjectRole.FamilyProp, toAnchor: 2f, anchorToWreck: 5f));
            input.Add(Subject(GradeCategory.Spectacle, 6f, 0.2f, 0f, 1f, role: SubjectRole.Wreck));
            var combo = SampleGrader.Score(input, S);
            Assert.AreEqual(7.2827586f * 1.5f, combo.Score, 1e-4f, "Family Tragedy x1.5");
            Assert.AreEqual(SampleFlags.Combo, combo.Flags);

            // The shoe is 7 m from the car seat: it scores 0, the sample is fact-checked, and the combo is gone.
            input.Subjects[2].DistanceToAnchor = 7f;
            var broken = SampleGrader.Score(input, S);
            Assert.AreEqual((0.9931034f + 0.7448276f + 4.8f) * 0.85f, broken.Score, 1e-4f);
            Assert.AreEqual(SampleFlags.FactCheck, broken.Flags);
        }

        static List<SampleResult> Scores(params (int count, float score)[] runs)
        {
            var list = new List<SampleResult>();
            foreach (var (count, score) in runs)
                for (int i = 0; i < count; i++) list.Add(new SampleResult { Score = score });
            return list;
        }

        [Test]
        public void BestWindowAndShortClip()
        {
            float best = ClipGrader.ClipScore(Scores((10, 1f), (50, 3f), (5, 0f)), S, out int start, out int length);
            Assert.AreEqual(3f, best, 1e-5f);
            Assert.AreEqual(10, start);
            Assert.AreEqual(50, length);

            // 25 samples = 5 s: mean 4 x (5 / 10) = 2.
            Assert.AreEqual(2f, ClipGrader.ClipScore(Scores((25, 4f)), S, out _, out _), 1e-5f);
        }

        [Test]
        public void LetterEdgesAndTags()
        {
            Assert.AreEqual(Grade.S, Letters.FromScore(24f, S));
            Assert.AreEqual(Grade.A, Letters.FromScore(23.99f, S));
            Assert.AreEqual(Grade.A, Letters.FromScore(17f, S));
            Assert.AreEqual(Grade.B, Letters.FromScore(11f, S));
            Assert.AreEqual(Grade.C, Letters.FromScore(6f, S));
            Assert.AreEqual(Grade.D, Letters.FromScore(3f, S));
            Assert.AreEqual(Grade.F, Letters.FromScore(2.99f, S));

            // 20 samples: Tragedy 70 %, Spectacle 25 %, Crime 5 %; 5 shaky (25 %), 4 dark (20 %), one combo run.
            var clip = new List<SampleResult>();
            for (int i = 0; i < 20; i++)
            {
                var r = new SampleResult { Score = 1f, Tragedy = 0.7f, Spectacle = 0.25f, Crime = 0.05f };
                if (i < 5) r.Flags |= SampleFlags.Shaky;
                if (i >= 10 && i < 14) r.Flags |= SampleFlags.Dark;
                if (i >= 15 && i < 18) r.Flags |= SampleFlags.Combo;
                clip.Add(r);
            }
            var b = ClipGrader.Grade(clip, S);
            Assert.AreEqual(CategoryTags.Tragedy | CategoryTags.Spectacle, b.Categories);
            Assert.AreEqual(SampleFlags.Shaky, b.Penalties);
            Assert.AreEqual(1, b.ComboCount);

            var taken = ClipGrader.Confiscated(20);
            Assert.AreEqual(Grade.F, taken.Letter);
            Assert.IsTrue(taken.Confiscated);
        }
    }
}
