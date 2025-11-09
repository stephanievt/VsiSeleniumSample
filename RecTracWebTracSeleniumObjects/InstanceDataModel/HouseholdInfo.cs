using System;
using System.Collections.Generic;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class HouseholdInfo
    {
        private readonly HouseholdMemberInfo primaryMember;
        private string primaryFirstName;
        private string primaryLastName;

        public HouseholdInfo()
        {
            HouseholdMembers = new List<HouseholdMemberInfo>();
            primaryMember = new HouseholdMemberInfo();    
            PrimaryFirstName = GeneralHelpers.RandomString(20);
            PrimaryLastName = GeneralHelpers.RandomString(20);
            HouseholdMembers.Add(primaryMember);
        }

        public int HouseholdNumber { get; set; }

        public string PrimaryFirstName
        {
            get
            {
                return primaryFirstName;
            }
            set
            {
                primaryFirstName = value;
                primaryMember.FirstName = value;
            }
        } 

        public string PrimaryLastName {
            get
            {
                return primaryLastName;
            }
            set
            {
                primaryLastName = value;
                primaryMember.LastName = value;
            }
        } 

        public string PrimaryFullName => PrimaryFirstName + " " + PrimaryLastName;

        public List<HouseholdMemberInfo> HouseholdMembers { get; set; }

        public string WebTracUserName { get; set; }

        public string WebTracPassword { get; set; }

        public string WebTracConfirmPassword { get; set; }

        /// <summary>  This formats a string of the HouseholdInfo contents. This can be helpful for a tester who wants to dump household information to the results.</summary>
        /// <returns>A <see cref="System.String"/> that represents this instance.</returns>
        public override string ToString()
        {
            // I am using a list here just to make the string manipulation code 
            // easy and clear.
            List<string> toReturn = new List<string>();
            toReturn.Add("Household Number: " + HouseholdNumber);
            toReturn.Add("First Name: " + PrimaryFirstName);
            toReturn.Add("Last Name: " + PrimaryLastName);
            toReturn.Add("WebTrac User Name: " + WebTracUserName);
            toReturn.Add("WebTrac Password: " + WebTracPassword);
            toReturn.Add("WebTrac Confirm Password: " + WebTracConfirmPassword);

            string toReturnString = "";

            foreach (var item in toReturn)
            {
                toReturnString = toReturnString + item + Environment.NewLine;
            }

            return toReturnString;
        }

        public bool MemberExists(HouseholdMemberInfo member)
        {
            foreach (HouseholdMemberInfo currentMember in HouseholdMembers)
            {
                if (currentMember.LastName == member.LastName && currentMember.FirstName == member.FirstName)
                {
                    return true;
                }
            }

            return false;
        }

        public enum LookupType
        {
            //Fill these in as needed.
            HouseholdNumber,
            HouseholdLastName
        }
    }
}
