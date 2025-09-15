using Dtos;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Models;

namespace Data
{
    public class A2Repo : IA2Repo
    {
        private readonly A2DbContext _dbContext;

        public A2Repo(A2DbContext context)
        {
            _dbContext = context;
        }

        // User methods
        public string AddUser(User user)
        {
            string username = user.UserName;

            if (GetUser(username) == null)
            {
                EntityEntry<User> e = _dbContext.Users.Add(user);
                _dbContext.SaveChanges();
                return "User successfully registered.";
            }
            else
            {
                return $"UserName {username} is not available";
            }
        }

        public User GetUser(string username)
        {
            User user = _dbContext.Users.FirstOrDefault(c => c.UserName == username);
            return user;
        }

        // Staff methods

        public String AddStaff(Staff staff)
        {
            string name = staff.Name;

            if (GetStaff(name) == null)
            {
                EntityEntry<Staff> e = _dbContext.Staff.Add(staff);
                _dbContext.SaveChanges();
                return "Staff successfully registered.";
            }
            else
            {
                return $"Staff Name {name} is not available";
            }
        }

        public Staff GetStaff(string name)
        {
            Staff staff = _dbContext.Staff.FirstOrDefault(c => c.Name == name);
            return staff;
        }


        public bool ValidLoginUser(string username, string password)
        {
            var user = _dbContext.Users.FirstOrDefault(u => u.UserName == username && u.Password == password);
            return user != null;
        }

        public bool ValidLoginStaff(string username, string password)
        {
            var staff = _dbContext.Staff.FirstOrDefault(s => s.Name == username && s.Password == password);
            return staff != null;
        }

        // Event methods
        public string AddEvent(Event newEvent)
        {
            EntityEntry<Event> e = _dbContext.Events.Add(newEvent);
            _dbContext.SaveChanges();
            return "Success";
        }

        public int EventCount()

        {
            int count = _dbContext.Events.Count();
            return count;
        }

        public Event GetEventById(int id)
        {
            Event retrievedEvent = _dbContext.Events.FirstOrDefault(c => c.Id == id);
            return retrievedEvent;
        }
    }
}