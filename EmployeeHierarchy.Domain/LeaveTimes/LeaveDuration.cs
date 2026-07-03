using System;
using System.Collections.Generic;
using Perago.SharedKernel.Abstraction.Domain;

namespace ERP.EmployeeHierarchy.Domain.LeaveTimes
{
    public class LeaveDuration : ValueObject
    {
        public DateTime StartDate { get; private set; }
        
        public DateTime EndDate { get; private set; }
        
        public double TotalDays { get; private set; }

        protected LeaveDuration() { }

        public LeaveDuration(DateTime startDate, DateTime endDate) : this()
        {
            this.StartDate = startDate;
            this.EndDate = endDate;
            this.TotalDays = (endDate - startDate).TotalDays + 1;
        }

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return StartDate;
            yield return EndDate;
            yield return TotalDays;
        }
    }
}