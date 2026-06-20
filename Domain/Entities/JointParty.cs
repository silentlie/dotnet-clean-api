using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Entities
{
    public class JointParty : Party
    {
        // People who are members of this joint party (many-to-many navigation)
        private readonly List<Person> _people = [];
        public IReadOnlyCollection<Person> People => _people.AsReadOnly();

        private JointParty() : base() { }

        // Domain ctor: create a joint party from given people
        public JointParty(IEnumerable<Person> people) : base()
        {
            ArgumentNullException.ThrowIfNull(people);
            var members = people.ToList();

            if (members.Any(p => p is null))
                throw new ArgumentException(
                    "Members cannot contain null values.",
                    nameof(people));

            if (members.Count < 2)
                throw new ArgumentException(
                    "A joint party must contain at least two people.",
                    nameof(people));

            if (members.Select(p => p.Id).Distinct().Count() != members.Count)
                throw new ArgumentException(
                    "A joint party cannot contain duplicate people.",
                    nameof(people));

            _people.AddRange(members);
        }

        public override string Name => _people != null && _people.Count != 0
            ? string.Join(" and ", _people.Select(p => p.Name))
            : "Joint Party";
    }
}
