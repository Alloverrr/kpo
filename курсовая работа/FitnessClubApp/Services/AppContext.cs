using FitnessClubApp.Services;
using FitnessClubApp.Storage;
using System;
using System.IO;

namespace FitnessClubApp
{
    public class AppContext
    {
        public ClubState State { get; }
        public JsonFileStore Store { get; }
        public AppSettings Settings { get; }

        public AuthService Auth { get; }
        public ScheduleService Schedule { get; }
        public ShopService Shop { get; }
        public AttendanceService Attendance { get; }
        public ReportService Report { get; }
        public FileLogger Logger { get; } = new("logs.txt");
        public AppContext()
        {
            string dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "club_data.json");

            Settings = AppSettings.Load();
            Store = new JsonFileStore(dataPath);
            State = Store.Load();

            Auth = new AuthService(State);
            Schedule = new ScheduleService(State, Auth);
            Shop = new ShopService(State, Auth);
            Attendance = new AttendanceService(State, Auth);
            Report = new ReportService(State, Auth);
        }

        public void SaveAll()
        {
            Store.Save(State);
            Settings.Save();
        }
    }
}