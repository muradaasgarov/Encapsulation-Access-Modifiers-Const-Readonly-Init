namespace Task_3
{
    public class User
    {
        private string username;
        private int age;
        private string password;

        public string Username
        {
            get { return username; }
            set
            {
                if (value == "")
                {
                    throw new Exception("Username bos ola bilmez.");
                }

                username = value;
            }
        }

        public int Age
        {
            get { return age; }
            set
            {
                if (value < 0)
                {
                    throw new Exception("Yas menfi ola bilmez.");
                }

                age = value;
            }
        }

        public string Password
        {
            get { return password; }
            set
            {
                if (value == "")
                {
                    throw new Exception("Password bos ola bilmez.");
                }

                if (value.Length < 8)
                {
                    throw new Exception("Password en az 8 simvol olmalidir.");
                }

                int upperCount = 0;
                int digitCount = 0;

                for (int i = 0; i < value.Length; i++)
                {
                    if (char.IsUpper(value[i]))
                    {
                        upperCount++;
                    }

                    if (char.IsDigit(value[i]))
                    {
                        digitCount++;
                    }
                }

                if (upperCount == 0)
                {
                    throw new Exception("Password-da en az bir boyuk herf olmalidir.");
                }

                if (digitCount == 0)
                {
                    throw new Exception("Password-da en az bir reqem olmalidir.");
                }

                password = value;
            }
        }

        public User(string username, string password)
        {
            Username = username;
            Password = password;
        }
    }
}
