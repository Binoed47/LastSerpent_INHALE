using UnityEngine;

namespace MonoPath
{
    public class GateDoor : MonoBehaviour
    {
        public Vector3 closedPos;
        public Vector3 openPos;
        public float speed = 4f;
        private bool _isOpen;

        public void SetOpen(bool open) => _isOpen = open;

        private void Update()
        {
            Vector3 target = _isOpen ? openPos : closedPos;
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        }
    }
}
