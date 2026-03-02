using Shared;
using System;
using System.Linq;

namespace LINQTut15.Distinct
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var participantsm1m2 = Repository.Meeting1.Participants.Concat(Repository.Meeting2.Participants);
            participantsm1m2.Print(" Meeting 1 and Meeting 2 Participants");

            var distinctParticipantsm1m2 = participantsm1m2.Distinct(); 
            distinctParticipantsm1m2.Print(" Meeting 1 and Meeting 2 distinct Participants"); // distinct will use the Employee.Equals and Employee.GetHashCode to determine the distinctness of the employees
            // if we comment the Employee.Equals and Employee.GetHashCode methods in the Employee class, then the distinct will use the default implementation of the Equals and GetHashCode methods, which will compare the references of the employees, and since the employees in the Meeting1 and Meeting2 are different instances, they will be considered as distinct, even if they have the same EmployeeNo and Name.

            var distinctParticipantsm1m2DistinctBy = participantsm1m2.DistinctBy(x => x.EmployeeNo);
            distinctParticipantsm1m2DistinctBy.Print(" Meeting 1 and Meeting 2 distinctby(x => x.EmployeeNo) Participants");

        }
    }
}
