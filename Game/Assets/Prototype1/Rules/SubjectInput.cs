namespace Stringer.Rules
{
    /// <summary>One subject in view in one sample, as the viewfinder measured it.</summary>
    public struct SubjectInput
    {
        public GradeCategory Category;
        public float BaseValue;
        /// <summary>Fraction of the frame the subject covers, 0-1.</summary>
        public float ScreenArea;
        /// <summary>0 = centre of frame, 1 = frame edge.</summary>
        public float OffCentre;
        public Visibility Visibility;
        /// <summary>How lit the subject is, 0-1 (LightZones).</summary>
        public float Light;
        public SubjectRole Role;
        /// <summary>Family props: metres to the nearest family anchor.</summary>
        public float DistanceToAnchor;
        /// <summary>Family props: metres from that anchor to the wreck.</summary>
        public float AnchorToWreck;
    }
}
