namespace clinic
{
    public class Service
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public Service(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }

    public class Doctor
    {
        public string Name { get; set; }
        public List<Service> OfferedServices { get; set; } = new List<Service>();
        public Doctor(string name)
        {
            Name = name;
        }

        public void AddService(Service service)
        {
            OfferedServices.Add(service);
        }
    }

    public class Patient
    {
        public string Name { get; set; }
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();

        public Patient(string name)
        {
            Name = name;
        }

        public Appointment ScheduleAppointment(Doctor doctor, DateTime date, List<Service> services)
        {
            var appointment = new Appointment(this, doctor, date, services);
            Appointments.Add(appointment);
            return appointment;
        }

        public string GetPatientName() => Name;
    }

    public class Appointment
    {
        public Patient Patient { get; }
        public Doctor Doctor { get; }
        public DateTime Date { get; }
        public List<Service> ServicesProvided { get; }
        public Bill Bill { get; private set; }

        public Appointment(Patient patient, Doctor doctor, DateTime date, List<Service> servicesProvided)
        {
            Patient = patient;
            Doctor = doctor;
            Date = date;
            ServicesProvided = servicesProvided;
        }

        public void GenerateBill()
        {
            Bill = new Bill(this);
        }

        public string TrackAppointment()
        {
            return $"Appointment - Date: {Date}, doctor {Doctor.Name}, patient {Patient.Name}";
        }
            
    }

    public class Bill
    {
        public Appointment Appointment { get; }
        public decimal TotalAmount { get; }
        public List<Service> Services { get; }

        public Bill(Appointment appointment)
        {
            Appointment = appointment;
            Services = appointment.ServicesProvided;
            TotalAmount = Services.Sum(s => s.Price);
        }

        public string GetBill()
        {
            var serviceDetails = string.Join("\n", Services.Select(s => $" - {s.Name}"));
            return $"Bill - {Appointment.Patient.Name}:\n{serviceDetails}\nTotal: RM{TotalAmount}";
        }
    }

    public class Clinic
    {
        public List<Service> MasterServices { get; private set; } = new List<Service>();
        public List<Doctor> Doctors { get; private set; } = new List<Doctor>();
        public List<Patient> Patients { get; private set; } = new List<Patient>();

        public void AddService(Service service) => MasterServices.Add(service);
        public void AddDoctor(Doctor doctor) => Doctors.Add(doctor);
        public void AddPatient(Patient patient) => Patients.Add(patient);
    }

    public class Program
    {
        public static void Main()
        {
            var clinic = new Clinic();

            var consultation = new Service("Consultation", 40);
            var xray = new Service("X-Ray", 1000);
            var bloodTest = new Service("Blood Test", 200);
            clinic.AddService(consultation);
            clinic.AddService(xray);
            clinic.AddService(bloodTest);

            var drChong = new Doctor("Chong");
            drChong.AddService(consultation);
            drChong.AddService(xray);

            var drLee = new Doctor("Lee");
            drLee.AddService(consultation);
            drLee.AddService(bloodTest);

            clinic.AddDoctor(drChong);
            clinic.AddDoctor(drLee);

            var patientJohn = new Patient("John");
            clinic.AddPatient(patientJohn);

            var appointment = patientJohn.ScheduleAppointment(drChong, DateTime.Now.AddDays(1),
                new List<Service> { consultation, xray });

            Console.WriteLine(appointment.TrackAppointment());

            appointment.GenerateBill();
            Console.WriteLine(appointment.Bill.GetBill());
        }
    }
}