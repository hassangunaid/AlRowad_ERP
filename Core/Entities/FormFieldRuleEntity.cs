using System;

namespace AlRowad_ERP.Core.Entities
{
    public class FormFieldRuleEntity
    {
        public int RuleID { get; set; }
        public string FormName { get; set; }
        public string ControlName { get; set; }
        public string ControlType { get; set; }
        public string DisplayLabel { get; set; }
        public bool IsRequired { get; set; }
        public bool IsActive { get; set; } = true;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}