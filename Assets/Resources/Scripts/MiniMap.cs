using UnityEngine;

namespace Resources.Scripts
{
    public class MiniMap : MonoBehaviour
    {
        public Transform _playerTransform; // ARCamera 
        public GameObject _playerPrefab; //Player Objekt 
        readonly float _playerIconOffset = 1.5f;

        
        void Update()
        {
            if (_playerTransform != null)
            {
                // Match the sprite's position to the player's position
                _playerTransform.transform.position = new Vector3(_playerTransform.position.x, _playerPrefab.transform.position.y - _playerIconOffset, _playerTransform.position.z);

                // Calculate the desired rotation for the player icon
                Quaternion desiredRotation = Quaternion.Euler(0f, _playerTransform.eulerAngles.y, 0f);

                // Match the player icon's rotation to the desired rotation
                _playerTransform.rotation = desiredRotation;

                _playerTransform.LookAt(_playerTransform); 

            }
        }
    }
}
