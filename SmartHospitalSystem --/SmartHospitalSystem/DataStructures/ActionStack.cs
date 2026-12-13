using SmartHospitalSystem.Models;

namespace SmartHospitalSystem.DataStructures
{
    public class ActionNode
    {
        public MedicalAction Data { get; set; }
        public ActionNode Next { get; set; }
        public ActionNode(MedicalAction data) => Data = data;
    }

    public class ActionStack
    {
        private ActionNode _top;
        public int Count { get; private set; }

        public void Push(MedicalAction action)
        {
            var node = new ActionNode(action) { Next = _top };
            _top = node;
            Count++;
        }

        public MedicalAction Pop()
        {
            if (_top == null) return null;
            MedicalAction act = _top.Data;
            _top = _top.Next;
            Count--;
            return act;
        }

        public MedicalAction[] GetAllTopToBottom()
        {
            var arr = new MedicalAction[Count];
            ActionNode curr = _top;
            int i = 0;
            while (curr != null)
            {
                arr[i++] = curr.Data;
                curr = curr.Next;
            }
            return arr;
        }
    }
}