using System.Collections.Generic;
using UnityEngine;

/// <summary>Nhân vật chính: đi/chạy, dash (có i-frame), combo 3 nhát, uống bình máu, bị đánh, chết.</summary>
public class Player : MonoBehaviour
{
    public enum State { Intro, Free, Attack, Dash, Heal, Hit, Dead }

    public float maxHp = 100f;
    public float hp;
    public int vials = 3;
    public State state = State.Intro;
    public bool facingRight = true;

    const float RunSpeed = 4.6f;
    const float DashSpeed = 11f;
    const float DashInvuln = 0.35f;
    const float DashCooldown = 0.55f;
    const float HealAmount = 45f;

    // Combo: tên clip, khung bắt đầu/kết thúc gây sát thương, tầm đánh, sát thương, đà lao tới
    struct Swing { public string clip; public int from, to; public float range, dmg, lunge; }
    static readonly Swing[] Swings =
    {
        new Swing { clip = "sword/attack_draw_slash1", from = 3, to = 4, range = 2.9f, dmg = 14f, lunge = 2.5f },
        new Swing { clip = "sword/attack_slash2_r2l",  from = 2, to = 3, range = 2.7f, dmg = 16f, lunge = 2.5f },
        new Swing { clip = "sword/attack_slash3_l2r",  from = 2, to = 3, range = 3.2f, dmg = 26f, lunge = 3.0f },
    };
    const string Sheathe = "sword/attack_sheathe";

    SpriteAnimator _anim;
    SpriteRenderer _sr;
    int _step;
    bool _buffered;
    bool _healApplied;
    float _dashDir, _dashT, _dashCd, _invuln, _hitKnock, _stateT;
    readonly HashSet<Enemy> _hitThisSwing = new HashSet<Enemy>();

    public bool Dead => state == State.Dead;

    public void Init(SpriteClipSet set)
    {
        _sr = gameObject.AddComponent<SpriteRenderer>();
        _sr.sortingOrder = 10;
        _anim = gameObject.AddComponent<SpriteAnimator>();
        _anim.set = set;
        hp = maxHp;
        state = State.Intro;
        _stateT = 0f;
        _anim.Play("nosword/lying");
    }

    void Update()
    {
        _stateT += Time.deltaTime;
        _dashCd -= Time.deltaTime;
        _invuln -= Time.deltaTime;
        // nhấp nháy khi bất tử sau khi dính đòn
        _sr.color = (_invuln > 0f && state != State.Dash && !Dead && Mathf.FloorToInt(_invuln * 20f) % 2 == 0)
            ? new Color(1f, 1f, 1f, 0.45f) : Color.white;

        switch (state)
        {
            case State.Intro: TickIntro(); break;
            case State.Free: TickFree(); break;
            case State.Attack: TickAttack(); break;
            case State.Dash: TickDash(); break;
            case State.Heal: TickHeal(); break;
            case State.Hit: TickHit(); break;
        }
        _sr.flipX = !facingRight;
    }

    void SetState(State s)
    {
        state = s;
        _stateT = 0f;
    }

    // ---------- Intro ----------
    void TickIntro()
    {
        if (_anim.Current == "nosword/lying")
        {
            if (_stateT > 1.4f) _anim.Play("nosword/stand_up", true);
        }
        else if (_anim.Finished)
        {
            _anim.Play("sword/idle");
            SetState(State.Free);
        }
    }

    // ---------- Free ----------
    void TickFree()
    {
        float dir = GameInput.Move;
        if (Mathf.Abs(dir) > 0.1f)
        {
            facingRight = dir > 0f;
            Move(dir * RunSpeed);
            _anim.Play("sword/run");
        }
        else _anim.Play("sword/idle");

        if (GameInput.AttackDown) StartSwing(0);
        else if (GameInput.DashDown && _dashCd <= 0f) StartDash();
        else if (GameInput.HealDown && vials > 0 && hp < maxHp) StartHeal();
    }

    // ---------- Attack ----------
    void StartSwing(int step)
    {
        _step = step;
        _buffered = false;
        _hitThisSwing.Clear();
        SetState(State.Attack);
        _anim.Play(Swings[step].clip, true);
    }

    void TickAttack()
    {
        if (_step >= Swings.Length) { TickSheathe(); return; }
        var sw = Swings[_step];
        int f = _anim.Frame;

        if (f < sw.to) Move((facingRight ? 1f : -1f) * sw.lunge);
        if (f >= sw.from && f <= sw.to) DealDamage(sw);
        if (GameInput.AttackDown && f >= 1) _buffered = true;

        // huỷ đòn bằng lăn sau khi vung xong
        if (GameInput.DashDown && _dashCd <= 0f && f > sw.to) { StartDash(); return; }

        if (_anim.Finished)
        {
            if (_buffered && _step + 1 < Swings.Length) StartSwing(_step + 1);
            else
            {
                _step = Swings.Length; // thu kiếm
                _anim.Play(Sheathe, true);
            }
        }
    }

    void TickSheathe()
    {
        bool wantsOut = Mathf.Abs(GameInput.Move) > 0.1f || GameInput.DashDown || GameInput.AttackDown || GameInput.HealDown;
        if (_anim.Finished || (wantsOut && _anim.Frame >= 1))
        {
            SetState(State.Free);
            if (GameInput.AttackDown) StartSwing(0);
            else if (GameInput.DashDown && _dashCd <= 0f) StartDash();
        }
    }

    void DealDamage(Swing sw)
    {
        float dirSign = facingRight ? 1f : -1f;
        foreach (var e in Enemy.All.ToArray())
        {
            if (e == null || e.Dead || _hitThisSwing.Contains(e)) continue;
            float dx = (e.transform.position.x - transform.position.x) * dirSign;
            if (dx < -0.4f || dx > sw.range) continue;
            _hitThisSwing.Add(e);
            e.TakeDamage(sw.dmg, transform.position.x, _step == Swings.Length - 1);
        }
    }

    // ---------- Dash ----------
    void StartDash()
    {
        float dir = GameInput.Move;
        if (Mathf.Abs(dir) > 0.1f) facingRight = dir > 0f;
        _dashDir = facingRight ? 1f : -1f;
        _dashCd = DashCooldown;
        _invuln = Mathf.Max(_invuln, DashInvuln);
        SetState(State.Dash);
        _anim.Play("sword/dash", true);
    }

    void TickDash()
    {
        float k = Mathf.Clamp01(_stateT / 0.5f);
        Move(_dashDir * DashSpeed * (1f - 0.65f * k));
        if (_anim.Finished) SetState(State.Free);
    }

    // ---------- Heal ----------
    void StartHeal()
    {
        vials--;
        _healApplied = false;
        SetState(State.Heal);
        _anim.Play("sword/heal", true);
    }

    void TickHeal()
    {
        if (!_healApplied && _anim.Frame >= 3)
        {
            _healApplied = true;
            hp = Mathf.Min(maxHp, hp + HealAmount);
            Fx.Burst(transform.position + Vector3.up * 1.2f, 10, Fx.Blood, 3f);
        }
        if (_anim.Finished) SetState(State.Free);
    }

    // ---------- Hit / Death ----------
    public bool TakeDamage(float dmg, float fromX)
    {
        if (Dead || _invuln > 0f || state == State.Intro) return false;
        hp -= dmg;
        _hitKnock = transform.position.x >= fromX ? 1f : -1f;
        Fx.Burst(transform.position + Vector3.up * 1.2f, 12, Fx.Blood);
        Fx.Shake(0.25f, 0.25f);
        Fx.HitStop(0.08f);
        if (hp <= 0f)
        {
            hp = 0f;
            SetState(State.Dead);
            _anim.Play("sword/death", true);
            return true;
        }
        _invuln = 0.9f;
        SetState(State.Hit);
        _anim.Play("sword/hit", true);
        return true;
    }

    void TickHit()
    {
        Move(_hitKnock * 3.5f * (1f - Mathf.Clamp01(_stateT / 0.4f)));
        if (_anim.Finished) SetState(State.Free);
    }

    // ---------- Util ----------
    void Move(float vx)
    {
        var p = transform.position;
        p.x = Mathf.Clamp(p.x + vx * Time.deltaTime, Game.MinX, Game.Instance.MaxXFor(p.x));
        transform.position = p;
    }
}
