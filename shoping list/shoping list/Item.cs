//array of strings start at d an daceapt stuf to add to the list add it to array 

namespace shoping_list
{
    class Item
    {
        private string name;
        public string Name
        {
            get 
            { 
                return name; 
            }
            set
            {
                name = value;
            }
        }
        
        private int amount;
        public int Amount
        {
            get
            {
                return amount;
            }
            set
            {
                amount = value;
            }
        }
        
        public Item(string name, int amount)
        {
            this.name = name;
            this.amount = amount;
        }



    }
}