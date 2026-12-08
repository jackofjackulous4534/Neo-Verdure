using UnityEngine;
using System.Collections.Generic;

public class EnemyAnimator : MonoBehaviour
{
    [SerializeField] Animator _animator;
    [SerializeField] string _idleAnimationName = "Idle";
    [SerializeField] string _walkAnimationName = "Walk";
    private Animations _currentAnimation = Animations.Idle;

    public enum Animations
    {
        Idle,
        Walk,
    }

    private Dictionary<Animations, string> jjj = new();

    private void Awake()
    {
        if (!_animator) Debug.LogError("EenemyAnimator requires an animator");
        jjj.Add(Animations.Idle, _idleAnimationName);
        jjj.Add(Animations.Walk, _walkAnimationName);
    }

    public void ChangeAnimation(Animations anim)
    {
        if (anim == _currentAnimation) return;
        _animator.Play(jjj[anim]);
    }
}
