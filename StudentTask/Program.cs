using System.Security.Cryptography.X509Certificates;

namespace StudentTask
{
    public class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student(1,"Seljan Khasiyeva");
            Student s2 = new Student(2, "Ali Shirinli");
            Student s3 = new Student(3, "Fidan Bayramova");
            Student s4 = new Student(4, "Fakhriyya Valiyeva");
            Student s5 = new Student(5, "Zeyneb Guliyeva");
            Student s6 = new Student(6, "Safar Mammadov");

            List<Student> students = new List<Student>();
            students.Add(s1);
            students.Add(s2);
            students.Add(s3);
            students.Add(s4);
            students.Add(s5);
            students.Add(s6);

            void AddStudent()
            {
                string FullName = Console.ReadLine();
                if (string.IsNullOrEmpty(FullName))
                {
                    Console.WriteLine("Xeta! Ad bos ola bilmez.");
                }
                Student newStudent = new Student(0, FullName);
                students.Add(newStudent);
            }

            while (true)
            {
                Console.WriteLine("MENU");
                Console.WriteLine("1. Telebe elave et");
                Console.WriteLine("2. Telebeye imtahan elave et");
                Console.WriteLine("3. Telebenin bir imtahan balına bax");
                Console.WriteLine("4. Telebenin bütün imtahanlarını göster");
                Console.WriteLine("5. Telebenin imtahan ortalamasını göster");
                Console.WriteLine("6. Telebeden imtahan sil");
                Console.WriteLine("0. Proqramı bitir");

                string input= Console.ReadLine();
                
              //  if(int.TryParse(input, out int choice))
             //   {
                //    switch(choice)
              //      {
                  //      case 0

               //     }
           //     }

            }

            
        }

        
    }
}
