M  = [1, 1.3, 1.7, 2.2, 2.8]          # Kiem day, Ho gia
MB = [1 + (m - 1) / 2 for m in M]      # Cung: nua phan tang
K, B = 100, 50
CRIT_P, CRIT_X = 0.25, 4.25
BLEED, POISON = 0.15, 0.10             # % K moi giay, 5 giay, khong cong don
def uptime(chance, rate, dur=5):       # xac suat hieu ung dang co
    return 1 - (1 - chance) ** (rate * dur)

def sword(t):
    k = K * M[t]; iv = 0.75 / (1.1 if t == 4 else 1)
    big = k * (1 - CRIT_P + CRIT_P * CRIT_X)
    small = 0.75 * k if t >= 3 else 0
    dps = (big + small) / iv
    dot = 0
    if t >= 3: dot = BLEED * k * uptime(0.25, 1 / iv)
    skill = 0
    if t >= 2: skill += 3 * k / 8                       # dap dat, hoi 8s
    if t == 4:
        skill += 2.0 * dps * 2 / 12                     # 20 nhat = 200% DPS trong 2s, hoi 12s
        dot = BLEED * k                                 # gan nhu luon co
    return dps + dot + skill

def bow(t):
    b = B * MB[t]; k = K * M[t]
    spd = [1, 1.1, 1.1, 1.5, 2.0][t]
    rate = spd / 0.45
    dps = b * rate
    if t >= 2: dps += 0.5 * b * rate * 0.7              # quy nho: 50% phat cung, 70% toc do
    dot = 0; skill = 0
    if t >= 3: skill += 0.75 * (b * rate * 3) / 10; dot = POISON * k * min(1, 3 / 10 + uptime(0.5 if t == 4 else 0, rate))
    if t == 4:
        dps += b * rate * 0.7                           # quy lon
        dps += 20 * b * rate / 100                      # mui ten bu moi 100 mui = 20 phat
    return dps + dot + skill

def hg(t):
    k = K * M[t]; cd = 10 if t == 4 else 15
    total = 25 * k                                      # 125% kiem thuong 15s
    dot = 0
    if t >= 3: dot = (BLEED + POISON) * k * 5 * 0.75 / cd
    return total / cd + dot

names = ["Thuong", "Hiem", "Su thi", "Huyen thoai", "Cam ky"]
base = sword(0)
print(f"{'bac':12} {'kiem':>8} {'cung':>8} {'hogia+':>8} {'tong(kiem+HG)':>14} {'xT1':>6}")
for t in range(5):
    s, b, h = sword(t), bow(t), hg(t)
    print(f"{names[t]:12} {s:8.0f} {b:8.0f} {h:8.0f} {s+h:14.0f} {(s+h)/(base+hg(0)):6.2f}")
print("crit Cam ky:", CRIT_X * K * M[4])

# Can lai M de moi bac manh hon bac truoc ~1,4 lan (kiem + Ho gia)
target = [1, 1.4, 2.0, 2.8, 4.0]
f = [(sword(t) + hg(t)) / M[t] for t in range(5)]
newM = [round(target[t] * f[0] / f[t], 2) for t in range(5)]
print("M moi:", newM)
M[:] = newM; MB[:] = [round(1 + (m - 1) / 2, 2) for m in M]
print("MB moi:", MB)
for t in range(5):
    s, b, h = sword(t), bow(t), hg(t)
    print(f"{names[t]:12} kiem {s:6.0f} cung {b:6.0f} ({b/s:4.0%}) HG {h:5.0f} tong {(s+h)/(base+hg(0)):4.2f} crit {CRIT_X*K*M[t]:5.0f} HGdot {25*K*M[t]/5:5.0f}/dot")

print("---- ban chot ----")
M[:] = [1, 1.4, 1.8, 2.0, 2.2]; MB[:] = [1, 1.2, 1.4, 1.5, 1.6]
for t in range(5):
    s, b, h = sword(t), bow(t), hg(t)
    print(f"{names[t]:12} kiem {s:6.0f} cung {b:6.0f} ({b/s:4.0%}) HG {h:5.0f} tong {(s+h)/(base+hg(0)):4.2f}x  crit {CRIT_X*K*M[t]:5.0f} dotHG {5*K*M[t]:5.0f}")
dps5 = sword(4) + hg(4)
hp = dps5 * 90 * 2.5
bar = hp / 200
print("Paimon HP (cung cap) =", round(hp), "1 vach =", round(bar), "crit max =", CRIT_X*K*M[4], "=", round(CRIT_X*K*M[4]/bar, 2), "vach")
print("flurry total T5 =", round(2.0 * (K*M[4]*(1-CRIT_P+CRIT_P*CRIT_X) + 0.75*K*M[4]) / (0.75/1.1) * 2), "=", round(2.0 * (K*M[4]*(1-CRIT_P+CRIT_P*CRIT_X) + 0.75*K*M[4]) / (0.75/1.1) * 2 / bar, 2), "vach")
print("lv factor per level for x3 per 9.25 levels:", round(3 ** (72/666), 4))
