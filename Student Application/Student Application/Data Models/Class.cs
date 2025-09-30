namespace Student_Application.Data_Models
{
    public class Class
    {
        public int ClassId { get; set; }

        public string ClassName { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;
    }
}
