using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using Prism.Commands;
using RevitAPITrainingLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiRoomNumerator
{
    public class MainViewViewModel
    {
        private ExternalCommandData _commandData;

        public List<Room> Rooms { get; } = new List<Room>();
        public DelegateCommand SaveCommand { get; }
        public int RoomStartNumber { get; set; }        

        public MainViewViewModel(ExternalCommandData commandData)
        {
            _commandData = commandData;
            Rooms = RoomsUtils.GetAllRooms(commandData);
            SaveCommand = new DelegateCommand(OnSaveCommand);
            RoomStartNumber = 1;
        }

        private void OnSaveCommand()
        {
            UIApplication uiApplication = _commandData.Application;
            UIDocument uIDocument = uiApplication.ActiveUIDocument;
            Document document = uIDocument.Document;

            if (Rooms.Count == 0)
                return;            

            using (var ts = new Transaction(document, "Room numerator"))
            {
                ts.Start();
                foreach (var room in Rooms)
                {                    
                    room.get_Parameter(BuiltInParameter.ROOM_NUMBER).Set("");
                    room.get_Parameter(BuiltInParameter.ROOM_NUMBER).Set((RoomStartNumber).ToString());
                    RoomStartNumber++;
                }             
                
                ts.Commit();
            }
            RaiseCloseRequest();
        }
        public event EventHandler CloseRequest;
        public void RaiseCloseRequest()
        {
            CloseRequest?.Invoke(this, EventArgs.Empty);
        }
    }
}
