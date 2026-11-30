using System.Collections.Generic;
using System.Linq;

namespace BusinessObjects
{
    public abstract class BusinessObject
    {
        private readonly List<BusinessRule> _rules = new List<BusinessRule>();
        private readonly List<string> _errors = new List<string>();

        public IReadOnlyList<string> Errors => _errors.AsReadOnly();

        protected void AddRule(BusinessRule rule) => _rules.Add(rule);

        public bool IsValid()
        {
            _errors.Clear();
            Validate();
            return !_errors.Any();
        }

        protected void AddError(string errorMessage) => _errors.Add(errorMessage);

        protected abstract void Validate();
    }
}
