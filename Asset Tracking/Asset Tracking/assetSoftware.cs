namespace Asset_Tracking
{
    using System;

    public partial class assetSoftware
    {
        public int linkId { get; set; }
        public int assetID { get; set; }
        public int softwareID { get; set; }
        public DateTime date { get; set; }

        public virtual asset asset { get; set; }
        public virtual software software { get; set; }
    }
}