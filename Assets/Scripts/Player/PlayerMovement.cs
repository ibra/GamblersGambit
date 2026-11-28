using UnityEngine;

namespace Casino.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        private Rigidbody2D _rb;
        private Animator _animator;

        [SerializeField] private PlayerGun gun;
        [SerializeField] private float speed;
        [SerializeField] private float facingSwitchMargin = 0.15f;

        private Vector2 _input;
        private Vector2 _facing = Vector2.down;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
        }

        private void Update()
        {
            ReadInput();
            UpdateAnimator();
        }

        private void FixedUpdate()
        {
            Move();
        }

        private void ReadInput()
        {
            _input = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            ).normalized;
        }

        private void Move()
        {
            _rb.MovePosition(_rb.position + _input * speed * Time.fixedDeltaTime);
        }

        private void UpdateAnimator()
        {
            UpdateFacing();

            // walking away from the aim direction plays the walk cycle in reverse
            bool backpedalling = Vector2.Dot(_input, _facing) < -0.1f;

            _animator.SetFloat("MoveX", _facing.x);
            _animator.SetFloat("MoveY", _facing.y);
            _animator.SetFloat("Speed", _input.sqrMagnitude);
            _animator.SetFloat("PlaybackSpeed", backpedalling ? -1f : 1f);
        }

        private void UpdateFacing()
        {
            Vector2 aim = gun.AimDirection;
            if (aim == Vector2.zero)
                return;

            float horizontalAim = Mathf.Abs(aim.x);
            float verticalAim = Mathf.Abs(aim.y);

            // sprite clips can't blend, so snap to one of the four directions and only
            // switch axis once the other one clearly dominates (no flicker on diagonals)
            bool facingHorizontal = _facing.x != 0f;
            if (facingHorizontal && verticalAim > horizontalAim + facingSwitchMargin)
                facingHorizontal = false;
            else if (!facingHorizontal && horizontalAim > verticalAim + facingSwitchMargin)
                facingHorizontal = true;

            _facing = facingHorizontal
                ? new Vector2(Mathf.Sign(aim.x), 0f)
                : new Vector2(0f, Mathf.Sign(aim.y));
        }
    }
}