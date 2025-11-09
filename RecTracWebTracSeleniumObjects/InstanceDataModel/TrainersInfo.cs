using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class TrainersInfo : IEnumerable<TrainerInfo>
    {

        private readonly List<TrainerInfo> _trainer = new List<TrainerInfo>();


        public void Add(TrainerInfo trainer)
        {
            _trainer.Add(trainer);
        }


        public TrainerInfo this[int i] => _trainer[i];

        public IEnumerator<TrainerInfo> GetEnumerator()
        {
            return _trainer.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
