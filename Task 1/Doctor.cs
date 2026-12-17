using System;
using System.Collections.Generic;
using System.Text;

namespace Task_1
{
    public class Doctor
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public Doctor(string fullName, int age, string email, string address)
        {
            FullName = fullName;
            Age = age;
            Email = email;
            Address = address;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Ad: {FullName},Yas:{Age}, Email:{Email},Unvan:{Address}");
        }
    }
    public class DoctorService
    {
        public Doctor[] Doctors;

        public DoctorService()
        {
            Doctors = new Doctor[]
                  {
            new Doctor("Eli Memmedov", 45, "ali@mail.com", "Bakı, Nerimanov"),
            new Doctor("Leyla Hesenova", 32, "leyla@mail.com", "Bakı, Yasamal"),
            new Doctor("Reşad Quliyev", 51, "reshad@mail.com", "Sumqayıt"),
            new Doctor("Aygun Eliyeva", 28, "aygun@mail.com", "Gence")
          };

        }

        public Doctor[] GetAll()
        {
            return Doctors;
        }

        public Doctor[] SearchByFullName(string search)
        {
            int count = 0;
            for (int i = 0; i < Doctors.Length; i++)
            {
                if (Doctors[i].FullName.ToLower().Contains(search.ToLower()))
                {
                    count++;
                }
            }
            Doctor[] result = new Doctor[count];
            int index = 0;
            for (int i = 0; i < Doctors.Length; i++)
            {
                if (Doctors[i].FullName.ToLower().Contains(search.ToLower()))
                {
                    result[index] = Doctors[i];
                    index++;
                }
            }

            return result;

        }

        public void SortByAge()
        {
            for (int i = 0; i < Doctors.Length - 1; i++)
            {
                for (int j = 0; j < Doctors.Length - 1 - i; j++)
                {
                    if (Doctors[j].Age > Doctors[j + 1].Age)
                    {
                        Doctor temp = Doctors[j];
                        Doctors[j] = Doctors[j + 1];
                        Doctors[j + 1] = temp;
                    }

                }
            }
        }


        public double GetAverageByAge()
        {
            if (Doctors.Length == 0)
            {
                return 0;
            }

            int sum = 0;
            foreach (Doctor doctor in Doctors)
            {
                sum += doctor.Age;
            }
            return (double)sum / Doctors.Length;
        }
    }
}

