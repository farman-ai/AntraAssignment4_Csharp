namespace Assignment04.Models {
    public class Student : Entity {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Department { get; set; }
        public double CGPA { get; set; }

        public override string ToString() => 
            $"[ID: {Id}] {Name} | Dept: {Department} | CGPA: {CGPA} | Email: {Email} | Phone: {Phone}";
    }
}