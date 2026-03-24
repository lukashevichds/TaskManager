using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime StartDate { get; set; }
        public bool IsComplete { get; set; }
        public TimeSpan Timer { get; set; }
        public TaskState TaskState { get; set; }
        public TaskImportance TaskImportance { get; set; }
        public TaskCategory TaskCategory { get; set; }
    }


    public enum TaskState
    {
        InProgress,
        /// <summary>
        /// The task is still in progress
        /// </summary>
        Completed,
        /// <summary>
        /// The task hasn't been started yet
        /// </summary>
        NotStarted,
        /// <summary>
        /// The task is late
        /// </summary>
        Late,
        /// <summary>
        /// The task has been archived
        /// </summary>
        Archived,
        /// <summary>
        /// The task has been marked as deleted
        /// </summary>
        Deleted
    }

    public enum TaskCategory
    {
        /// <summary>
        /// Tasks related to your job, like meetings, project deadlines, or professional development activities
        /// </summary>
        Work,
        /// <summary>
        /// Daily routines, hobbies, or personal goals
        /// </summary>
        Personal,
        /// <summary>
        /// HouseShould chores, repairs, or home improvement projects
        /// </summary>
        Home,
        /// <summary>
        /// Exersice routes, meal planing, doctor's appointments, or meditation
        /// </summary>
        HealthWelbeing,
        /// <summary>
        /// Budgeting, bill payments, and financial plaining
        /// </summary>
        Finance,
        /// <summary>
        /// Grocery lists, clothing, or shopping needs
        /// </summary>
        Shopping,
        /// <summary>
        /// Family gatherings, social events, or activities with friends
        /// </summary>
        SocialFamily,
        /// <summary>
        /// Study sessions, assignments, or education goals
        /// </summary>
        Education,
        /// <summary>
        /// Plaining for trips, packing lists, or travel itineraries
        /// </summary>
        Travel,
        /// <summary>
        /// Tasks like going to the post office, bank, or dry cleaners
        /// </summary>
        Errands,
        /// <summary>
        /// Time set aside for hobbies or leisure activities
        /// </summary>
        HobbiesLeisure,
        /// <summary>
        /// Community services or hobbies or volunteering activities
        /// </summary>
        VolunteeringCommunity,
        /// <summary>
        /// Special dates and celebrations
        /// </summary>
        BirthdaysAnniversaires,
        /// <summary>
        /// Larger tasks that might span over multiple days or weeks
        /// </summary>
        LongTermGoals,
        /// <summary>
        /// Larger tasks that might span over multiple days or weeks
        /// </summary>
    }

    public enum TaskImportance
    {
        /// <summary>
        /// Low importance. Suitable for tasks that are not urgent and can be deffered
        /// </summary>
        Low,

        /// <summary>
        /// Medium importance. For tasks that are of regular priority
        /// </summary>
        Medium,

        /// <summary>
        /// High importance. Tasks that need to be completed soon are not critical
        /// </summary>
        High,

        /// <summary>
        /// Critical importance. These tasks have highest priority and often have tight deadlines or significant consequences if not in time.
        /// </summary>
        Critical,
    }
}
