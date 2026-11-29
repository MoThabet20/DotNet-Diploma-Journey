using System.Text;

namespace CustomStringClass
{
    internal class CustomStringClass
    {
        #region Properties
        char[] word;
        public int Length => word.Length;
        public char this[int index]
        {
            //set
            //{
            //    if (index<0||index > word.Length)
            //        throw new IndexOutOfRangeException();
            //    word[index] = value; 
            //}

            get
            {
                if (index < 0 || index > word.Length)
                    throw new IndexOutOfRangeException();
                return word[index];
            }
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return new string(word);
        }

        #region Indexing
        public int IndexOf(char c)
        {
            //iterate from start to end
            int index = -1;
            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == c)
                {
                    index = i;
                    break;
                }
            }
            return index;
        }

        public int LastIndexOf(char c)
        {
            //iterate from end to start
            int index = -1;
            for (int i = word.Length - 1; i >= 0; i--)
            {
                if (word[i] == c)
                {
                    index = i;
                    break;
                }
            }
            return index;
        }
        #endregion

        #region StringModifiacation

        public CustomStringClass Substring(int start, int length)
        {
            //validation
            //if(start<=0||length<=0||start+length>word.Length)
            //    throw new ArgumentException();

            char[] result = new char[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = this[start + i];
                //start++;
            }
            //return this array as a customString
            return new CustomStringClass(new string(result));
        }

        public CustomStringClass Replace(char oldChar, char newChar)
        {
            //create a new array to display the result
            // because working immutable (not change the orignal array)
            char[] result = new char[word.Length];
            for (int i = 0; i < word.Length; i++)
            {
                //result[i] = word[i];
                //if (word[i] ==oldChar)
                //    result[i] = newChar;
                result[i] = (word[i] == oldChar) ? newChar : word[i];
            }
            return new CustomStringClass(new string(result));
        }

        public CustomStringClass Replace(string oldChunk, string newChunck)
        {
            //validation
            if (oldChunk == null || newChunck == null)
                throw new ArgumentException();
            if (oldChunk.Length == 0)
                throw new ArgumentException();

            int i = 0;
            StringBuilder builder = new StringBuilder();
            while (i < word.Length)
            {
                //make match as a true default
                bool match = true;
                //forloop in oldChunck to check the position start at i
                for (int j = 0; j < oldChunk.Length; j++)
                {
                    //condition to check if it at position start or not
                    if (i + j > word.Length || word[i + j] != oldChunk[j])
                    {
                        match = false;
                        break;
                    }
                }
                //if match --> append in the result, then skip oldchunck Length
                if (match)
                {
                    bool validStart = i == 0 || word[i - 1] == ' ';
                    bool validEnd = i + oldChunk.Length == word.Length ||
                                    word[i + oldChunk.Length] == ' ';
                    if (validStart && validEnd)
                    {
                        builder.Append(newChunck);
                        i += oldChunk.Length;
                    }
                    else
                    {
                        builder.Append(word[i]);
                        i++;
                    }
                }

                //if not match --> add the current char, then i++
                else
                {
                    builder.Append(word[i]);
                    i++;
                }
            }

            return new CustomStringClass(builder.ToString());
        }

        public CustomStringClass Reverse()
        {
            char[] result = new char[word.Length];

            for (int i = 0; i < word.Length; i++)
            {
                //result[word.Length - 1 - i] = word[i];
                result[i] = word[word.Length - 1 - i];

            }
            return new CustomStringClass(new string(result));
        }

        public List<CustomStringClass> Split(char delimiter)
        {
            //count # of parts will be generated

            //create arr[] parts with the count
            List<CustomStringClass> result = new List<CustomStringClass>();

            //forloop on the part if i find delimiter cut the previous chunk
            int startPosition = 0;
            for (int i = 0; i <= word.Length; i++)
            {
                if (i != word.Length && word[i] != delimiter)
                    continue;
                int length = i - startPosition;
                //char[] newPart = new char[length];
                //for (int j = 0; j < length; j++)
                //{
                //    newPart[j] = word[startPosition + j];
                //}
                //result.Add(new CustomStringClass (new string(newPart)));
                result.Add(Substring(startPosition, length));
                startPosition = i + 1;
            }
            //return CustomStringClass[] of objects
            return result;
        }

        public CustomStringClass Trim()
        {
            int startPosition = 0;
            int endPosition = word.Length - 1;//because position 0 based
            //for loop form start
            while (startPosition < word.Length && word[startPosition] == ' ')
            {
                startPosition++;
            }
            while (endPosition >= 0 && word[endPosition] == ' ')
            {
                endPosition--;
            }
            if (startPosition > endPosition)
                return new CustomStringClass(" ");

            //length need to +1
            //int length = endPosition - startPosition + 1;
            return Substring(startPosition, endPosition - startPosition + 1);
        }

        public CustomStringClass TrimFromStart()
        {
            int startPosition = 0;
            //int endPosition = word.Length - 1;//because position 0 based
            //for loop form start
            while (startPosition < word.Length && word[startPosition] == ' ')
            {
                startPosition++;
            }

            //length need to +1
            //int length = endPosition - startPosition + 1;
            return Substring(startPosition, startPosition + 1);
        }

        public CustomStringClass TrimFromEnd()
        {
            int startPosition = 0;
            int endPosition = word.Length - 1;//because position 0 based
            while (endPosition >= 0 && word[endPosition] == ' ')
            {
                endPosition--;
            }
            if (startPosition > endPosition)
                return new CustomStringClass(" ");

            //length need to +1
            //int length = endPosition - startPosition + 1;
            return Substring(startPosition, endPosition + 1);
        }

        public CustomStringClass RemoveSpaces()
        {
            int count = 0;
            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == ' ')
                    count++;
            }
            char[] chars = new char[word.Length - count];
            //for loop on word to
            int j = 0;
            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == ' ')
                    continue;

                chars[j] = word[i];
                j++;
            }
            return new CustomStringClass(new string(chars));
        }

        #endregion

        #region Operator overloading 

        public static CustomStringClass operator +(CustomStringClass string1, CustomStringClass string2)
        {
            string comined = string1.ToString() + string2.ToString();
            return new CustomStringClass(comined);
        }

        public static CustomStringClass operator +(CustomStringClass string1, string string2)
        {
            string comined = string1.ToString() + string2;
            return new CustomStringClass(comined);
        }

        public static CustomStringClass operator +(string string1, CustomStringClass string2)
        {
            string comined = string1 + string2.ToString();
            return new CustomStringClass(comined);
        }
        public static bool operator ==(CustomStringClass string1, CustomStringClass string2)
        {
            if (string1.Equals(string2))
                return true;
            else
                return false;

        }

        public static bool operator !=(CustomStringClass string1, CustomStringClass string2)
        {
            if (!string1.Equals(string2))
                return true;
            else
                return false;
        }

        public static implicit operator CustomStringClass(string value)
        {
            return new CustomStringClass(value);
        }

        public static implicit operator CustomStringClass(int key)
        {
            char mychar = (char)key;
            return new CustomStringClass(key.ToString());
        }

        #endregion

        #region ComparisonAndHashing 

        public override bool Equals(object? obj)
        {
            if (obj is not CustomStringClass other)
                return false;

            if (obj == null || other.Length != this.Length)
                return false;

            for (int i = 0; i < this.Length; i++)
            {
                if (this[i] != other[i])
                { return false; break; }
            }
            return true;
        }

        public override int GetHashCode()
        {
            //return a uniqe num for the current obj
            return word.ToString().GetHashCode();
        }

        public int ComapareTo(CustomStringClass obj)
        {
            if (obj == null || this == null)
                throw new ArgumentNullException();
            bool isEqual = this.Equals(obj);
            //forloop on the 2string
            if (this.Length > obj.Length)
            {
                for (int i = 0; i < obj.Length; i++)
                {
                    if (this[i] <= obj[i])
                        return -1;
                    else if (this[i] >= obj[i])
                        return 1;

                }
            }

            //check the length
            if (isEqual)
                return 0;
            else if (this.Length > obj.Length)
                return 1;
            else
                return -1;

        }

        public static CustomStringClass Join(char seprator, CustomStringClass[] Items)
        {
            StringBuilder Big = new StringBuilder();
            for (int i = 0; i < Items.Length; i++)
            {
                if (Items == null || Items.Length == 0)
                {
                    Big.Append("Not Values found");
                    break;
                }
                Big.Append(Items[i]);

                if (i != Items.Length - 1)
                    Big.Append(seprator);

            }
            return new CustomStringClass(Big.ToString());
        }

        #endregion

        #region String Search 

        public bool StartWith(string value)
        {
            if (value == null || value.Length > word.Length)
            {
                throw new IndexOutOfRangeException();
                return false;
            }

            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] != word[i])
                    return false;
            }
            return true;
        }

        public bool EndWith(string value)
        {
            if (value == null || value.Length > word.Length)
            {
                throw new IndexOutOfRangeException();
                return false;
            }
            int startIndex = word.Length - value.Length;
            for (int i = 0; i < value.Length; i++)
            {
                if (word[i + startIndex] != value[i])
                    return false;
            }
            return true;
        }

        int SearchString(string value)
        {
            //loop on word array to know the start index
            for (int i = 0; i <= Length - value.Length; i++)
            {
                bool isFound = true;
                for (int j = 0; j < value.Length; j++)
                {
                    if (word[i + j] != value[j])
                    {
                        isFound = false;
                        break;
                    }
                }
                if (isFound)
                    return i;
            }
            return -1;
        }

        public bool Contains(string value)
        {
            //validate Input
            if (string.IsNullOrEmpty(value) || value.Length > word.Length)
                throw new ArgumentException();


            //loop on word array to know the start index
            bool isFound = SearchString(value)>0?true:false;
            return false;
        }

        public CustomStringClass[] GetWords()
        {
            //intialize a new char[] to sve the new verse
            List<CustomStringClass> words = new List<CustomStringClass>();
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < Length; i++)
            {
                if (word[i] != ' ')
                    builder.Append(word[i]);
                else
                {
                    if (builder.Length > 0)
                    {

                        words.Add(builder.ToString());
                        builder.Clear();
                    }
                }
            }
            if (builder.Length > 0)
                words.Add(builder.ToString());

            return words.ToArray();
        }

        #endregion

        #region AdvancedModification 

        public CustomStringClass Insert(int index, string input)
        {
            //validate input
            if (string.IsNullOrEmpty(input) || input.Length > word.Length)
                throw new IndexOutOfRangeException();
            //create a new char[] with the nw size
            char[] newWord = new char[Length + input.Length];
            //copy chars before index
            for (int i = 0; i < index; i++)
                newWord[i] = word[i];
            //add the input elements
            for (int i = 0; i < input.Length; i++)
                newWord[index + i] = input[i];

            //add remaining chars
            //for (int i = index+ input.Length; i <newWord.Length; i++)
            //{
            //    newWord[i] = word[index];
            //    index++;
            //}
            //another loop for the same answer
            for (int i = index; i < Length; i++)

                newWord[i + input.Length] = word[i];

            return new CustomStringClass(newWord);
        }

        public CustomStringClass Remove(int index,int length)
        {
            //validate index
            if (index<0||index>Length)
                throw new IndexOutOfRangeException();

            //create a new char[] with the nw size
            char[] newWord = new char[Length -length ];
            //copy chars before index
            for (int i = 0; i < index; i++)
                newWord[i] = word[i];
            //copy after index
            for (int i = index+length; i <Length; i++)
                newWord[i-length] = word[i];
            return new CustomStringClass(newWord);
        }

        public CustomStringClass PadLeft(int totalWidth, char input)
        {
            //validate input
            if(totalWidth < 0)
                throw new ArgumentException();
            if (totalWidth <= Length)
                return new CustomStringClass(new string(word));
            
            //create a new array with totalwidth
            char [] newWord = new char[totalWidth];
            
            //for loop to make a padleft function
            int inputCount = totalWidth - Length;
            for (int i = 0;i < inputCount; i++)
            {
                newWord[i]= input;
            }
            //adding the word chars to new array
            for (int i = 0; i <Length; i++)
            {
                newWord[inputCount+i] = word[i];
            }
            //return a result 
            return new CustomStringClass(newWord);
        }

        public CustomStringClass PadRight(int totalWidth, char input)
        {
            //validate input
            if (totalWidth <= Length)
                throw new IndexOutOfRangeException();

            //create a new array with totalwidth
            char[] newWord = new char[totalWidth];
            
            //adding the word chars to new array
            for (int i = 0; i < Length; i++)
            {
                newWord[i] = word[i];
            }
            //for loop to make a padleft function
            for (int i = Length; i < totalWidth; i++)
            {
                newWord[i] = input;
            }

            //return a result 
            return new CustomStringClass(newWord);
        }

        public CustomStringClass ReplaceSubString(string oldValue,string newValue)
        {
            //validate Input
            if (string.IsNullOrEmpty(oldValue) || oldValue.Length > word.Length)
                return new CustomStringClass();


            //loop on word array to know the start index
            int index = SearchString(oldValue);
            if (index < 0)
                return new CustomStringClass(oldValue);

           CustomStringClass afterRemove = this.Remove(index, oldValue.Length);
            return afterRemove.Insert(index, newValue);
        }

        public CustomStringClass[] SplitByLength(int length)
        {
            if (length <= 0)
                throw new ArgumentException();

            List<CustomStringClass> result = new List<CustomStringClass>();

            char[] newArray = new char[length];
            
            for (int i = 0;i < Length;i+=length)
            {
                int newLength = Math.Min(length, Length - i);
                result.Add(this.Substring(i,newLength));   
            }
            return result.ToArray();
        }

        public CustomStringClass Truncate(int totalWidth,string value)
        {
            //validate input
            if (totalWidth <=0)
                throw new IndexOutOfRangeException();

            ////create a new array with totalwidth
            //char[] newWord = new char[totalWidth];

            ////adding the word chars to new array
            //for (int i = 0; i < totalWidth-value.Length; i++)
            //{
            //    newWord[i] = word[i];
            //}
            ////for loop to make a padleft function
            //for (int i = 0; i < value.Length; i++)
            //{
            //    newWord[totalWidth - value.Length+i] = value[i];
            //}
            var newWord = this.Substring(0, totalWidth);

            //return a result 
            return newWord+value;
        }

        public CustomStringClass Normalize()
        {
            StringBuilder builder = new StringBuilder();
            bool isSpace = false;
            for (int i = 0; i < Length; i++)
            {
                if (word[i] == ' ' && !isSpace)
                {
                    builder.Append(word[i]);
                    isSpace = true;
                }
                else if (word[i]!=' ')
                {
                    builder.Append(word[i]);
                    isSpace = false;
                }
            }
            return builder.ToString();
        }

        public CustomStringClass ToTitleCase()
        {
            char [] newArray = new char[Length];

            bool CapitalNext = true;
            for (int i = 0; i < Length; i++)
            {
                if (word[i]==' ')
                {
                    newArray[i] = word[i];
                    CapitalNext = true;
                }
                else if (CapitalNext)
                {
                    newArray[i]= char.ToUpper(word[i]);
                    CapitalNext = false;
                }
                else
                {
                    newArray[i] = word[i];
                    CapitalNext= false;
                }
            }
            return new CustomStringClass( new string(newArray) );
        }

        public CustomStringClass SubstringBefore(string delimiter)
        {
            //detect the delimiter index
            int index = SearchString(delimiter);
            return (index < 0) ? new CustomStringClass("") 
                    : this.Substring(0,index); 
        }

        public CustomStringClass SubstringAfter(string delimiter)
        {
            //detect the delimiter index
            int index = SearchString(delimiter);
            return (index < 0) ? new CustomStringClass("")
                    : this.Substring(index + delimiter.Length, Length - index - delimiter.Length);
        }

        public CustomStringClass[] SplitLines()
        {
            //intialize a new char[] to sve the new verse
            List<CustomStringClass> words = new List<CustomStringClass>();
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < Length; i++)
            {
                if (word[i] != '\n')
                    builder.Append(word[i]);
                else
                {
                    if (builder.Length > 0)
                    {

                        words.Add(builder.ToString());
                        builder.Clear();
                    }
                }
            }
            if (builder.Length > 0)
                words.Add(builder.ToString());

            return words.ToArray();

        }

        public int CountOccurences(char c)
        {
            int count = 0;
            for (int i = 0; i < Length; i++)
            {
                if (word[i]==c)
                    count++;
            }
            return count;
        }

        #endregion

        #region Utility Methods 
        
        //Clone()
        public CustomStringClass Clone()
        {
            char [] newArray = new char[Length];
            for (int i = 0; i < Length; i++)
            {
                newArray[i] = word[i];
            }
            return new CustomStringClass(new string(newArray));
        }

        //IsNUllOrEmpty
        public static bool IsNUllOrEmpty(string value)
        {
            if(value == null||value.Length==0)
                return true;
            else
                return false;
        }
              
        public static bool IsNUllOrWitheSpace(string value)
        {
            if (value == null)
                return true;
            for (int i = 0; i < value.Length; i++)
            {
                if (!char.IsWhiteSpace(value[i]))
                    return false;
            }
            return true;
        }

        public bool EqualsIgnoreCase (CustomStringClass other)
        {
            bool isValid = true;
            for (int i = 0; i < Length; i++)
            {
                if (char.ToUpper(word[i]) != char.ToUpper(other[i]))
                    isValid = false;
            }
            return true;
        }


        #endregion



        #endregion

        #region Constructor Optoins
        public CustomStringClass()
        {
            word = Array.Empty<char>();
        }

        public CustomStringClass(string value)
        {

            word = value?.ToCharArray() ?? Array.Empty<char>();
        }


        public CustomStringClass(IEnumerable<char> value)
        {
            word = value?.ToArray<char>() ?? Array.Empty<char>();
        }

        public CustomStringClass(char c, int count)
        {
            word = new char[count];
            for (int i = 0; i < count; i++)
            {
                word[i] = c;
            }
        }
        #endregion
    }
}
