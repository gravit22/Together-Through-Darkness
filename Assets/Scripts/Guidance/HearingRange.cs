using UnityEngine;

namespace Guidance
{
    [ExecuteAlways]
    public class HearingRange : MonoBehaviour
    {
        private float _radius = 5;
        public float Radius
        {
            get => _radius;
            set
            {
                _radius = value;
                AdjustArea();
            }
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        private void AdjustArea()
        {
            gameObject.transform.localScale = new Vector3(_radius * 2, gameObject.transform.localScale.y, _radius * 2);
        }
    }
}
