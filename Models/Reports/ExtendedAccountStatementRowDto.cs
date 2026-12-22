using System;

namespace AlRowad_ERP.Models.Reports
{
    public class ExtendedAccountStatementRowDto
    {
        // 1. التسلسل الهرمي للحساب (الأب + الابن)
        public string Parent_Acc_ID { get; set; } = string.Empty;
        public string Parent_Acc_Name { get; set; } = string.Empty;
        public string Acc_ID { get; set; } = string.Empty;
        public string Acc_Name { get; set; } = string.Empty;

        // 2. نوع السطر والعملة (0=افتتاحي، 1=حركة تفصيلية، 2=تجميعي)
        public int Row_Type { get; set; }
        public int Currency_ID { get; set; }
        public string Currency_Name { get; set; } = string.Empty;
        public string Original_Cur_Name { get; set; } = string.Empty;
        public decimal Exchange_Rate { get; set; } = 1m;

        // 3. بيانات الحركة والمستند
        public DateTime Trans_Date { get; set; }
        public int Journal_ID { get; set; }
        public int Source_ID { get; set; }
        public string Display_Doc_No { get; set; } = string.Empty;
        public string Doc_Type_Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Document_Details_Text { get; set; } = string.Empty;

        // 4. المبالغ والأرصدة
        public decimal Opening_Balance { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Foreign_Debit { get; set; }
        public decimal Foreign_Credit { get; set; }
        public decimal Running_Balance { get; set; }
        public string Running_Balance_Type { get; set; } = string.Empty;
        public string Post_Status { get; set; } = string.Empty;
        public int Movements_Count { get; set; }

        // 5. بيانات الرقابة والتدقيق
        public string Created_By_Name { get; set; } = string.Empty;
        public DateTime? Created_At { get; set; }
        public DateTime? Updated_At { get; set; }

        // 6. مجاميع المجموعة (لكل حساب + عملة) وتفقيطها — مدمجة لـ RDLC
        public decimal Total_Debit { get; set; }
        public decimal Total_Credit { get; set; }
        public decimal Final_Balance { get; set; }
        public string Balance_Type_Text { get; set; } = string.Empty;
        public string Amount_In_Words { get; set; } = string.Empty;

        // 7. أعلام التهيئة المدمجة للتحكم داخل RDLC بدون Parameters فرعية
        public bool Show_Running_Balance { get; set; }
        public bool Show_Document_Details { get; set; }
        public bool Show_Audit_Info { get; set; }
        public bool Is_Local_Equivalent_Mode { get; set; }
        public int View_Mode { get; set; }
        public string Posting_Mode_Label { get; set; } = string.Empty;
        public string Period_Text { get; set; } = string.Empty;
    }
}
