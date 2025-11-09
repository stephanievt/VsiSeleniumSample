using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class LeaguesInfo : IEnumerable<LeagueInfo>
    {
        private readonly List<LeagueInfo> leagues = new List<LeagueInfo>();

        public void Add(LeagueInfo league)
        {
            leagues.Add(league);
        }

        public int Count => leagues.Count;

        public LeagueInfo this[int i] => leagues[i];

        public IEnumerator<LeagueInfo> GetEnumerator()
        {
            return leagues.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
