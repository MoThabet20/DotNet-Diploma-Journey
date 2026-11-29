using System.Collections;

namespace CustomGenericList
{
    //for adding a foreach functonality to my List
    //1- inherit from IEnumerable<T> interface
    //2- Implement his methods
    //3- yield keyword to pause sending this item until a consumer request it
    //   from his foreach(main program)
    public class ItLegenedList<T> : IList<T>,IEnumerable<T>,ICollection<T>
    {
        #region Properties
        T[] Items;
        public int Count { get; set; }
        public int Capacity { get; set; }
        int CurrentIndex { get; set; }
        Stack<T> stack;
        public bool IsReadOnly => throw new NotImplementedException();

        public T this[int index]
        {
            get
            {
                if (index < 0 || index > CurrentIndex)
                    throw new IndexOutOfRangeException();
                return Items[index];
            }
            set
            {
                if (index < 0 || index > CurrentIndex)
                    throw new IndexOutOfRangeException();
                Items[index] = value;
            }
        }

        public List<T> this[string indexes]
        {
            //Read-Only
            get
            {
                if (string.IsNullOrEmpty(indexes))
                    throw new IndexOutOfRangeException();
                string[] indexesArray = indexes.Split(',');
                List<T> values = new List<T>();
                foreach (string index in indexesArray)
                {
                    if (Items[Convert.ToInt32(index)] == null)
                        continue;

                    values.Add(Items[Convert.ToInt32(index)]);
                }
                return values;
            }
            //set
            //{
            //    if (index < 0 || index > Items.Length)
            //        throw new IndexOutOfRangeException();
            //    Items[index] = value;
            //}
        }
        #endregion

        #region Constructor Options
        public ItLegenedList()
        {
            Capacity = 4;
            Items = new T[Capacity];
            Count = 0;
            CurrentIndex = 0;
            stack = new Stack<T>();
        }

        public ItLegenedList(int capacity)
        {
            Capacity = capacity;
            Items = new T[capacity];
            Count = 0;
            CurrentIndex = 0;
            stack = new Stack<T>();

        }

        public ItLegenedList(IEnumerable<T> collection)
        {
            int nCount = GetEnumerableCount(collection);
            Items = new T[nCount];
            foreach (var item in collection)
                Add(item);
            stack = new Stack<T>();

        }
        #endregion

        #region Methods
        #region Adding
        public void Add(T item)
        {
            if (CurrentIndex >= Items.Length)
                Resize(Items.Length + 4);

            Items[CurrentIndex] = item;
            CurrentIndex++;
            Count++;

        }

        public void AddRange(IEnumerable<T> userItems)
        {
            int nCount = GetEnumerableCount(userItems);
            //compare the current length of items
            //with (its count + length of newItems)
            if (Items.Length < Count + nCount)
                Resize(Count + nCount);

            //copy items form userItems arr to Items arr
            foreach (var item in userItems)
            {
                Items[CurrentIndex] = item;
                CurrentIndex++;
                Count++;
            }
        }

        public void Insert(int index, T item)
        {
            //check index in arange
            if (index < 0 || index > Count)
                throw new IndexOutOfRangeException();

            //check resize availability
            if (Count >= Items.Length)
                Resize(Items.Length + 4);
            //shift right to the list elements

            ShiftRight(index, item, 1);

            //increase currentIndex and Count
            CurrentIndex++;
            Count++;
        }

        public void InsertRange(int index, T[] userItems)
        {
            //check index in arange
            if (index < 0 || index > Count)
                throw new IndexOutOfRangeException();

            int nCount = GetEnumerableCount(userItems);

            //check resize availability
            //compare the current length of items with (its count + length of newItems)
            if (Items.Length < Count + nCount)
                Resize(Count + nCount);

            //shift right to the list elements
            ShiftRight(index, userItems,nCount);

        }
        #endregion

        #region  Removing
        public void RemoveAt(int index)
        {
            if (index < 0 || index > CurrentIndex)
                throw new IndexOutOfRangeException();

            ShiftLeft(index);
            Count--;
            CurrentIndex--;
        }

        public bool Remove(T item)
        {
            int index = IndexOf(item);
            ShiftLeft(index);
            Count--;
            CurrentIndex--;
            return true;
        }

        public void RemoveRange(int index, int count)
        {
            if (index >= 0 && count > 0 && count <= Count - index)
            {
                ShiftLeft(index, count);
                Count -= count;
                CurrentIndex = Count;
            }
            //resize Items arrray to current length for memory manamgement
            if (Count < Items.Length / 2)
                Resize(Items.Length / 2);
        }

        public void Clear()
        {
            Items = new T[Capacity];
            CurrentIndex = 0;
            Count = 0;

        }

        public void RemoveAll()
        {
            //to set the last elements by default values
            for (int i = 0; i < Count; i++)
            {
                Items[i] = default(T);
            }
        }
        #endregion

        #region Helpers
        void Resize(int newLength)
        {
            //create a new arr
            T[] newItems = new T[newLength];
            //copy in the new array
            Array.Copy(Items, newItems, Count);

            Items = newItems;
        }

        void ShiftLeft(int index, int count)
        {
            for (int i = index; i < Count - count; i++)
            {
                if (Items[i] == null)
                    break;
                stack.Push(Items[i]);
                Items[i] = Items[i + count];
            }

            //to set the last elements by default values
            for (int i = Count - count; i < Count; i++)
            {
                Items[i] = default(T);
            }
        }

        void ShiftRight(int index, T item, int numberOfItems)
        {
            for (int i = Count; i > index; i--)
            {
                Items[i] = Items[i - numberOfItems];
            }
            Items[index] = item;

            //to set the last elements by default values
            for (int i = index; i < numberOfItems + index; i++)
            {
                Items[i] = default(T);
                Count++;
                CurrentIndex++;
            }
        }

        void ShiftRight(int index, T[] item, int numberOfItems)
        {
            //shift right
            for (int i = Count - 1; i >= index; i--)
            {
                Items[i + numberOfItems] = Items[i];
            }
            //set values starts from index
            for (int i = 0; i < numberOfItems; i++)
            {
                Items[index + i] = item[i];
                //increase currentIndex and Count
                CurrentIndex++;
                Count++;
            }

            //to set the last elements by default values
            for (int i = index; i < numberOfItems + index; i++)
            {
                Items[i] = default(T);
            }
        }

        void ShiftLeft(int index)
        {
            stack.Push(Items[index]);
            for (int i = index; i < Items.Length - 1; i++)
            {
                if (Items[i] == null)
                    break;
                Items[i] = Items[i + 1];
            }

            if (Items[Items.Length - 1] != null)
                Items[Items.Length - 1] = default(T);
        }

        public int IndexOf(T item)
        {

            for (int i = 0; i < Items.Length; i++)
            {
                if (EqualityComparer<T>.Default.Equals(Items[i], item))
                    return i;
            }
            return -1;
        }

        public int IndexOf(T item, IEqualityComparer<T> comparer)
        {

            for (int i = 0; i < Items.Length; i++)
            {
                if (comparer.Equals(Items[i], item))
                    return i;
            }
            return -1;
        }
        #endregion

        #region others
        public T[] ToArray()
        {
            //create a new arr
            T[] newItems = new T[Count];
            //copy in the new array
            Array.Copy(Items, newItems, Count);

            return newItems;
        }
        public void Reverse()
        {
            T[]reversed= new T[Count];
            for (int i = 0;i < Count;i++)
            {
                reversed[i]= Items[Count-i-1];
            }
            Items = reversed;
        }
        public void Sort()
        {
            Array.Sort(Items);
        }

        public IEnumerator<T> GetEnumerator()
        {
            foreach (T item in Items)
            {
                yield return item;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        int GetEnumerableCount(IEnumerable<T>collection)
        {
            int nCount = 0;
            foreach (var item in collection)
                nCount++;
            return nCount;
        }
        public bool Contains(T item)
        {
           return IndexOf(item) >-1;
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            Array.Copy(Items, 0, array, arrayIndex, Count);
        }

        public void Undo()
        {
            T item = stack.Pop();
            Add(item);
        }

        public void UndoAll()
        {
            foreach (var item in stack)
            {
                Add(item);
            }
            
        }
        #endregion

        #endregion
    }
}