using Models;

namespace Data
{
    public interface IA2Repo
    {
        // User methods
        string AddUser(User user);
        User GetUser(string username);

        // Staff methods

        String AddStaff(Staff staff);
        Staff GetStaff(string name);

        //Authentication method
        bool ValidLoginUser(string username, string password);
        bool ValidLoginStaff(string username, string password);

        // Event methods
        String AddEvent(Event newEvent);

        int EventCount();

        Event GetEventById(int id);
    }
}
