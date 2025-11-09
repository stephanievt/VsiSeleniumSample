using System.Collections;
using System.Collections.Generic;

namespace Resulter
{
    public class Tags : IEnumerable<Tag>
    {

        private readonly List<Tag> _tags = new List<Tag>();

        public void Add(Tag tag)
        {
            _tags.Add(tag);
        }

        public string GetTagNameFromId(int id)
        {
            Tags allTags = new Tags();
            allTags.GetTagList();
            foreach (Tag tag in allTags)
            {
                if (tag.Id == id)
                {
                    return tag.Name;
                }
            }

            return null;
        }

        private void GetTagList()
        {
            // I am not going to get from customizations. 
            Tag currentTag = new Tag();
            currentTag.Id = 1;
            currentTag.Name = "Next Gen UI";
            _tags.Add(currentTag);

            currentTag = new Tag();
            currentTag.Id = 2;
            currentTag.Name = "Legacy UI";
            _tags.Add(currentTag);

            currentTag = new Tag();
            currentTag.Id = 3;
            currentTag.Name = "Fees";
            _tags.Add(currentTag);

            currentTag = new Tag();
            currentTag.Id = 4;
            currentTag.Name = "Rules";
            _tags.Add(currentTag);

            currentTag = new Tag();
            currentTag.Id = 5;
            currentTag.Name = "Criteria";
            _tags.Add(currentTag);

            currentTag = new Tag();
            currentTag.Id = 6;
            currentTag.Name = "Advanced Criteria";
            _tags.Add(currentTag);


            currentTag = new Tag();
            currentTag.Id = 7;
            currentTag.Name = "VS Reserved System Codes";
            _tags.Add(currentTag);

            currentTag = new Tag();
            currentTag.Id = 8;
            currentTag.Name = "SuperGrid";
            _tags.Add(currentTag);

            currentTag = new Tag();
            currentTag.Id = 9;
            currentTag.Name = "CrudClone";
            _tags.Add(currentTag);

            currentTag = new Tag();
            currentTag.Id = 10;
            currentTag.Name = "Management Automation Project";
            _tags.Add(currentTag);

            currentTag = new Tag();
            currentTag.Id = 11;
            currentTag.Name = "RecTrac Automation Project";
            _tags.Add(currentTag);

            currentTag = new Tag();
            currentTag.Id = 12;
            currentTag.Name = "WebTrac Automation project";
            _tags.Add(currentTag);

        }

        public IEnumerator<Tag> GetEnumerator()
        {
            return _tags.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
