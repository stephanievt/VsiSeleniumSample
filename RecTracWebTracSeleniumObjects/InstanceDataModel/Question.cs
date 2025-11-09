using System;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class Question : IComparable<Question>
    {
        public enum EntryType
        {
            Textbox,
            DropDown, // This covers the differetn drop down types across RecTrac, WebTrac modern and WebTrac legacy
            Textarea
        }

        public string QuestionText { get; set; }

        public EntryType ElementEntryType { get; set; }

        public string Answer { get; set; }

        // When questions are retrieved from the screen, the id of the input element is the same as the FOR for the lable.
        // we keep this internally so that the value may be determined for entering the value into the input element.
        // This is for internal use only and should not be included in things like equalities and the like.
        public string QuestionIdForInput { get; set; }

        //public bool Equals(Question question)
        //{
        //    if (this.QuestionText != question.QuestionText)
        //    {
        //        return false;
        //    }

        //    if (this.ElementEntryType != question.ElementEntryType)
        //    {
        //        return false;
        //    }

        //    return true;
        //}


        public void SetIdFromActual(Question actualQuesion)
        {
            if (!Equals(actualQuesion))
            {
                throw new ApplicationException("The questions are not equal, cannot set id.");
            }

            this.QuestionIdForInput = actualQuesion.QuestionIdForInput;

        }

        public bool Equals(Question other)
        {
            if (this.QuestionText != other.QuestionText) return false;
            if (this.ElementEntryType != other.ElementEntryType) return false;
            return true;
        }

        public bool Equals(Question other, bool checkAnser)
        {
            if (this.QuestionText != other.QuestionText) return false;
            if (this.ElementEntryType != other.ElementEntryType) return false;
            if (this.Answer != other.Answer) return false;
            return true;
        }

        public int CompareTo(Question other)
        {
            if (ReferenceEquals(this, other)) return 0;
            if (ReferenceEquals(null, other)) return 1;
            return string.Compare(QuestionText, other.QuestionText, StringComparison.Ordinal);
        }
    }
}
