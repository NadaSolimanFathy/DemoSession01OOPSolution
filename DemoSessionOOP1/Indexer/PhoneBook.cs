namespace DemoSessionOOP1.Indexer
{
    internal struct PhoneBook
    {
        #region Fields / Attributes
        private int[]? numbers;
        private string[]? names;
        #endregion

        public int Size { get; }



        public PhoneBook(int size)
        {
            Size=size;

            numbers = new int[size];
            names = new string[size];
        }

        #region Methods

        public void AddNewPerson(int position, int number, string name)
        {
            if (names!= null && numbers!= null)
            {
                if (position < Size)
                {
                    names[position]=name;
                    numbers[position]=number;
                }
            }

        }


        public int GetPersonNumber(string name)
        {
            if (names!= null && numbers!= null)
            {
                for (int i = 0; i<Size; i++)
                {
                    if (names[i] ==name)
                        return numbers[i];
                }
            }
            return -1;
        }


        public void SetPersonNumber(string name, int newNumber)
        {
            if (names!= null && numbers!= null)
            {
                for (int i = 0; i<Size; i++)
                {
                    if (names[i] ==name)
                    {
                        numbers[i] =newNumber;
                        return;
                    }
                }
            }
        }
        #endregion

        #region Indexer



        //note["nada"] --> number
        public int this[int position, int number, string name]
        {

            set
            {
                if (names!= null && numbers!= null)
                {
                    if (position < Size)
                    {
                        names[position]=name;
                        numbers[position]=number;
                    }
                }
            }
        }
        public int this[string name]
        {
            get
            {
                if (names!= null && numbers!= null)
                {
                    for (int i = 0; i<Size; i++)
                    {
                        if (names[i] ==name)
                            return numbers[i];
                    }
                }
                return -1;
            }
            set
            {
                if (names!= null && numbers!= null)
                {
                    for (int i = 0; i<Size; i++)
                    {
                        if (names[i] ==name)
                        {
                            numbers[i] =value;
                            return;
                        }
                    }
                }
            }
        }

        #endregion
    }
}
