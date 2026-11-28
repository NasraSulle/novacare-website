namespace NovaCare.Shared.DTOs.ReportDTOs
{
    public class ReportPreviewDto<T>
    {
        public string ReportType { get; set; } = string.Empty;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public List<T>? Data { get; set; }
        public ClaimDetailsPacket? ClaimPacket { get; set; }
    }

    public class ClaimDetailsPacket
    {
        public string InsuranceProvider { get; set; } = string.Empty;
        public string ClaimNumber { get; set; } = string.Empty;
        public string ClaimPatient { get; set; } = string.Empty;
        public string ClaimPatientId { get; set; } = string.Empty;
        public int ClaimPatientVisitId { get; set; }
        public string PatientCard { get; set; } = string.Empty;
        public string Auth { get; set; } = string.Empty;
    }
}
