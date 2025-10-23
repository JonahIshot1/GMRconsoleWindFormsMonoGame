//array of strings start at d an daceapt stuf to add to the list add it to array 

using System.Runtime.CompilerServices;

namespace shoping_list
{
    class ShoppingList
    {

        private Item[] items;
        private int Count = 0;
        private int weirdCount = 0;
        public ShoppingList()
        {
            items = new Item[4];
        }
      
        public int getCount()
        {
            return Count+weirdCount;
        }
        public void AddItem (Item item)
        {

            for(int i = 0; i < Count; i++)
            {
                if (item.Name == items[i].Name)
                {
                    items[i].Amount = items[i].Amount+1;
                    weirdCount++;
                    return;
                }    
            }




            if (items.Length <= Count)
            {

                Item[] tempItems = new Item[Count*2];
                for (int i = 0; i < Count; i++)
                {
                    tempItems[i] = items[i];
                }
                tempItems[Count] = item;

                items = tempItems;
               
            }
            else
            {
                items[Count] = item;
            }


            Count++;

        }
        public void RemoveItem(Item item)
        {
            if (item.Name.Length < 3)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR (Nothing is being removed)");
                Console.ForegroundColor = ConsoleColor.Cyan;
                return;
            }

            bool isWordThere = false;
            for (int i = 0; i < Count; i++)
            {
                if (items[i].Name == item.Name.Substring(2))
                {
                    isWordThere = true;
                }
            }
            if (isWordThere == false)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR (Cant remove and item that is not in the array)");
                Console.ForegroundColor = ConsoleColor.Cyan;
                return;
            }
            for (int i = 0; i < Count; i++)
            {
                if (item.Name == items[i].Name)
                {
                    if (items[i].Amount>1)
                    {
                        items[i].Amount = items[i].Amount - 1;
                        weirdCount--;
                        return;
                    }
                }
            }
            bool hasEncounteredtheBadword = false;
            Item[] tempstring = new Item[Count];
            for (int i = 0; i < Count ; i++)
            {
                if (item.Name.Substring(2) != items[i].Name && hasEncounteredtheBadword == false)
                {
                    tempstring[i] = items[i];
                }
                else if (item.Name.Substring(2) == items[i].Name && hasEncounteredtheBadword == false)
                {
                    hasEncounteredtheBadword = true;
                }
                if(hasEncounteredtheBadword == true && item.Name.Substring(2) != items[i].Name)
                {
                    tempstring[i-1] = items[i];
                }

            }
            for (int i = 0; i < Count -1 ; i++)
            {
                items[i] = tempstring[i];
            }
            Count--;
        }
        public string[] getList()
        {
            string[] newlis = new string[Count];
            for (int i = 0; i < Count; i++)
            {
                newlis[i] = ($"{items[i].Name} {items[i].Amount}");
            }
            return newlis;
        }

    }
}