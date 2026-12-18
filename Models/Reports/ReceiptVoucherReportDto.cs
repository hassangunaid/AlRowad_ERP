using System;

namespace AlRowad_ERP.Models
{
    public class ReceiptVoucherReportDto
    {
        // الرأس والرقابة
        public int Voucher_ID { get; set; }
        public string Voucher_No { get; set; } = string.Empty;
        public DateTime Voucher_Date { get; set; }
        public int Doc_Type_ID { get; set; }
        public string Doc_Type_Name { get; set; } = string.Empty;
        public string Receipt_Method_Label { get; set; } = string.Empty; // نقدي / بنكي
        public string Box_Acc_ID { get; set; } = string.Empty;
        public string Box_Acc_Name { get; set; } = string.Empty;
        public int Header_Cur_ID { get; set; }
        public string Header_Cur_Name { get; set; } = string.Empty;
        public decimal Header_Exchange_Rate { get; set; }
        public decimal Header_Amount { get; set; }
        public decimal Header_Amount_Foreign { get; set; }
        public string Header_Notes { get; set; } = string.Empty;
        public string Post_Status_Label { get; set; } = string.Empty; // مرحّل / غير مرحّل
        public string Created_By_Name { get; set; } = string.Empty;
        public DateTime? Created_At { get; set; }
        public string Updated_By_Name { get; set; } = string.Empty;
        public DateTime? Updated_At { get; set; }

        // سطور التفاصيل (grid_Details)
        public string Acc_ID { get; set; } = string.Empty;
        public string Acc_Name { get; set; } = string.Empty;
        public string Line_Notes { get; set; } = string.Empty;
        public int Currency_ID { get; set; }
        public string Currency_Name { get; set; } = string.Empty;
        public decimal Exchange_Rate { get; set; }
        public decimal Amount_Foreign { get; set; }
        public decimal Amount_Credit { get; set; }
    }
}