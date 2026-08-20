namespace Med3Core.IAMNC.Business.Queries.IAMNC4030
{
    public class UserPolicyEntity
    {
        public int IdMinLen { get; set; }

        public int IdDisableInDays { get; set; }

        public string DPass { get; set; }

        public int PassMinLen { get; set; }

        public string PassNoSameIdName { get; set; }

        public string PassNoSpecChar { get; set; }

        public string PassMixCharNum { get; set; }

        public string PassNoDefault { get; set; }

        public int PassNoSamePastTimes { get; set; }

        public string PassNoChange { get; set; }

        public int PassChangeInDays { get; set; }

        public string IdUnlockDefault { get; set; }

        public int IdUnlockInMins { get; set; }

        public int IdLockInContTimes { get; set; }

        public int IdDisableInNonContTimes { get; set; }
    }
}
