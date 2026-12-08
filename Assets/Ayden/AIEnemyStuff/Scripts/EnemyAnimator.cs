using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Animator))]
public class EnemyAnimator : MonoBehaviour
{
    private Animator _animator;
    [SerializeField] string _idleAnimationName = "Idle";
    [SerializeField] string _walkAnimationName = "Walk";
    private Animations _currentAnimation = Animations.Idle;

    public enum Animations
    {
        Idle,
        Walk,
    }

    private Dictionary<Animations, string> AnimNameMapper = new();

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        AnimNameMapper.Add(Animations.Idle, _idleAnimationName);
        AnimNameMapper.Add(Animations.Walk, _walkAnimationName);
    }

    public void PlayAnimation(Animations anim)
    {
        if (anim == _currentAnimation) return;
        //Debug.Log($"playing anim:{AnimNameMapper[anim]}");
        _animator.Play(AnimNameMapper[anim]);
        _currentAnimation = anim;
    }
}
