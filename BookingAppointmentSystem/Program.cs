using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BookingAppointmentSystem
{
    internal class Program
    {
        public class BookingAppointment
        {
            public string PId {  get; set; }
            public string PName {  get; set; }
            public string PDisease {  get; set; }
            public void PDetails()
            {
                Console.WriteLine($"[Patient] ID:{PId}, Name:{PName} , Disease :{PDisease}");
            }
        }
        public interface IDoctor
        {
            void Consult(string Treatment );
        }
        public class Surgeon : IDoctor
        {
            public void Consult(string Treatment)
            {
                Console.WriteLine($"{Treatment} Operation Will Be Performed ");
            }
        }
        public class GeneralPhysician : IDoctor
        {
            public void Consult(string Treatment)
            {
                Console.WriteLine($"{Treatment} Physician Will Be Performed ");
            }
        }
        public interface IPayment
        {
            void Pay(string Pname);
        }
        public class CashPayment : IPayment
        {
            public void Pay(string Pname)
            {
                Console.WriteLine($"{Pname} Payment Paid By Cash.");
            }
        }
        public class OnlinePayment : IPayment
        {
            public void Pay(string Pname)
            {
                Console.WriteLine($"{Pname} Payment Paid By Online.");
            }
        }
        public class Insurance : IPayment
        {
            public void Pay(string Pname)
            {
                Console.WriteLine($"{Pname} Payment Paid By Insurance.");
            }
        }
        public interface INotification
        {
            void Send(string Pname);
        }
        public class Email : INotification
        {
            public void Send(string Pname)
            {
                Console.WriteLine($"Email Send to {Pname}");
            }
        }
        public class SMS : INotification
        {
            public void Send(string Pname)
            {
                Console.WriteLine($"SMS Send to {Pname}");
            }
        }

        public class AppointmentManager
        {
            private readonly IDoctor _doctor;
            private readonly IPayment _payment;
            private readonly INotification _notification;
            public AppointmentManager(IDoctor doctor, IPayment payment, INotification notification)
            {
                _doctor = doctor;
                _payment = payment;
                _notification = notification;
            }

            public void ManageAppointment(BookingAppointment appointment)
            {
                appointment.PDetails();
                _doctor.Consult(appointment.PDisease);
                _payment.Pay(appointment.PName);
                _notification.Send(appointment.PName);
            }
        }

        public class AppManager
        {
            public void Manager()
            {
                var appointment = new BookingAppointment
                {
                    PId = "1",
                    PName = "Safia",
                    PDisease = "LegBroken"
                };
                IDoctor doctor = new Surgeon();
                IPayment payment = new OnlinePayment();
                INotification notification = new Email();
                AppointmentManager appmanager = new AppointmentManager(doctor, payment, notification);
                appmanager.ManageAppointment(appointment);
                Console.ReadLine();
            }
        }
        static void Main(string[] args)
        {
            AppManager appManager = new AppManager();
            appManager.Manager();
            
        }
    }
}
