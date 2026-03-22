using UnityEditor;
using UnityEngine;
using static Won.Constants;

namespace Won
{
    public class CatRoam : MonoBehaviour
    {
        private Animator _animator;
        private SpriteRenderer _renderer;

        [SerializeField] private Vector2 _minBounds;
        [SerializeField] private Vector2 _maxBounds;
        [SerializeField] private float _moveSpeed;
        [SerializeField] private float _minRestTime;
        [SerializeField] private float _maxRestTime;

        private CatState _currentState;
        private Vector2 _targetPosition;
        private Vector2 _currentPosition;
        private float _restTime;
        private float _restTimer;


        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            SetRestTime();
        }

        private void Update()
        {
            if (_animator == null)
                return;

            Vector3 currentPos = transform.position;
            _currentPosition = new Vector2(currentPos.x, currentPos.y);

            switch (_currentState)
            {
                case CatState.Rest:
                    UpdateRestState();
                    break;
                case CatState.Walk:
                    UpdateWalkState();
                    break;
            }
        }

        private void UpdateRestState()
        {
            _restTimer += Time.deltaTime;
            if (_restTimer >= _restTime)
            {
                SetTargetPosition();
                _currentState = CatState.Walk;
                _restTimer = 0;
                _animator.SetBool(CatWalk, true);
            }   
        }

        private void UpdateWalkState()
        {
            transform.position = Vector2.MoveTowards(transform.position, _targetPosition, _moveSpeed * Time.deltaTime);
            
            if ((_currentPosition - _targetPosition).sqrMagnitude < 0.1f)
            {
                SetRestTime();
                _currentState = CatState.Rest;
                _animator.SetBool(CatWalk, false);
            }
        }

        private void SetTargetPosition()
        {
            float x = Random.Range(_minBounds.x, _maxBounds.x);
            float y = Random.Range(_minBounds.y, _maxBounds.y);
            _targetPosition = new Vector3(x, y, 0);
            Flip(x);
        }

        private void SetRestTime() => _restTime = Random.Range(_minRestTime, _maxRestTime);

        private void Flip(float xPosition)
        {
            if (_renderer == null)
                return;

            _renderer.flipX = _currentPosition.x < xPosition;
        }
        
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            var center = new Vector3((_minBounds.x + _maxBounds.x) / 2, (_minBounds.y + _maxBounds.y) / 2, 0);
            var size = new Vector3(Mathf.Abs(_maxBounds.x - _minBounds.x), Mathf.Abs(_maxBounds.y - _minBounds.y), 0);
            Gizmos.DrawCube(center, size);
        }
    }
}