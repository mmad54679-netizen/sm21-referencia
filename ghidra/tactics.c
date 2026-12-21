// ===== cTactics$$.ctor @ 0x109f9c0 =====

undefined8 cTactics___ctor(long param_1)

{
  return **(undefined8 **)(param_1 + 0x18);
}



// ===== cTactics$$.ctor @ 0x10a0580 =====

void cTactics___ctor(void)

{
  long lVar1;
  undefined8 unaff_x19;
  byte in_stack_00000000;
  undefined8 in_stack_00000010;
  
  lVar1 = func_0x010b8878();
  *(undefined8 *)(lVar1 + 0x38) = unaff_x19;
  if ((in_stack_00000000 & 1) != 0) {
    func_0x00e89c90(in_stack_00000010);
  }
  return;
}



// ===== Tactics$$GetFormationPositionName @ 0x125d744 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void Tactics__GetFormationPositionName(undefined8 *param_1,undefined8 param_2)

{
  long lVar1;
  long lVar2;
  long lVar3;
  long lVar4;
  long lVar5;
  long lVar6;
  undefined8 uVar7;
  long lVar8;
  undefined8 uVar9;
  ulong uVar10;
  int iVar11;
  long unaff_x19;
  uint uVar12;
  int unaff_w22;
  long in_stack_00000010;
  undefined8 uStack0000000000000018;
  
  lVar1 = func_0x02bfbc50(param_2,*param_1,0);
  if (lVar1 != 0) {
    lVar1 = func_0x0240d6cc(lVar1,0);
    lVar2 = func_0x02416858();
    if ((lVar2 != 0) && (lVar2 = func_0x02bfbc50(lVar2,_DAT_03deadc8,0), lVar2 != 0)) {
      lVar2 = func_0x0240d6cc(lVar2,0);
      lVar3 = func_0x02416858();
      if ((lVar3 != 0) && (lVar3 = func_0x02bfbc50(lVar3,_DAT_03df40f8,0), lVar3 != 0)) {
        lVar3 = func_0x0240d6cc(lVar3,0);
        lVar4 = func_0x02416858();
        if ((lVar4 != 0) && (lVar4 = func_0x02bfbc50(lVar4,_DAT_03e03000,0), lVar4 != 0)) {
          lVar4 = func_0x0240d6cc(lVar4,0);
          lVar5 = func_0x02416858();
          if ((lVar5 != 0) &&
             ((((lVar5 = func_0x02bfbc50(lVar5,_DAT_03ddbf60,0), lVar5 != 0 &&
                (lVar5 = func_0x0240d6cc(lVar5,0), lVar2 != 0)) &&
               (lVar6 = func_0x02416858(lVar2,0), lVar6 != 0)) &&
              (lVar6 = func_0x02bfbc50(lVar6,_DAT_03dd8ae8,0), lVar6 != 0)))) {
            lVar6 = func_0x0240d6cc(lVar6,0);
            uStack0000000000000018 = 0;
            func_0x022eec68(&uStack0000000000000018,0x7b2,1,1,0,0,0,0);
            uVar7 = func_0x012e6100(0);
            if (((lVar1 != 0) && (lVar8 = func_0x02416858(lVar1,0), lVar8 != 0)) &&
               (lVar8 = func_0x02bfbc50(lVar8,_DAT_03d922a8,0), lVar8 != 0)) {
              uVar9 = func_0x0240d6cc(lVar8,0);
              *(undefined8 *)(in_stack_00000010 + 0xd8) = uVar9;
              lVar8 = func_0x02416858(lVar1,0);
              if ((lVar8 != 0) && (lVar8 = func_0x02bfbc50(lVar8,_DAT_03e03000,0), lVar8 != 0)) {
                uVar9 = func_0x0240d6cc(lVar8,0);
                *(undefined8 *)(in_stack_00000010 + 0xd0) = uVar9;
                func_0x02416928(lVar2,unaff_w22 == 2,0);
                if (lVar3 != 0) {
                  func_0x02416928(lVar3,unaff_w22 == 1,0);
                  if (unaff_w22 == 2) {
                    if ((lVar6 != 0) && (lVar6 = func_0x02416858(lVar6,0), lVar6 != 0)) {
                      uVar7 = func_0x02bfbc50(lVar6,_DAT_03d9a350,0);
                      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
                         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
                        func_0x010ec624(_DAT_03dcac18);
                      }
                      uVar10 = func_0x025dc104(uVar7,0,0);
                      if ((uVar10 & 1) != 0) {
                        func_0x0125d340(uVar10,uVar7);
                      }
                      if ((lVar4 != 0) && (lVar4 = func_0x02416ef0(lVar4,0), lVar4 != 0)) {
                        func_0x02416928(lVar4,0,0);
                        func_0x02416928(lVar3,0,0);
                        func_0x02416928(lVar2,1,0);
                        lVar1 = func_0x01824308(lVar1,_DAT_03d88dc8);
                        if ((lVar1 != 0) && (func_0x0135cf30(lVar1,1,0), lVar5 != 0)) {
                          func_0x02416928(lVar5,0,0);
                          if ((**(long **)(_DAT_03da5f30 + 0xb8) != 0) &&
                             (lVar1 = *(long *)(**(long **)(_DAT_03da5f30 + 0xb8) + 0x18),
                             lVar1 != 0)) {
                            iVar11 = *(int *)(lVar1 + 0x18);
                            if (2 < iVar11) {
                              iVar11 = 3;
                            }
                            *(int *)(in_stack_00000010 + 0xa0) = iVar11;
                            *(undefined4 *)(in_stack_00000010 + 0xa4) = 0;
                            return;
                          }
                        }
                      }
                    }
                  }
                  else {
                    if (unaff_w22 != 1) {
                      return;
                    }
                    if ((lVar4 != 0) && (lVar4 = func_0x02416ef0(lVar4,0), lVar4 != 0)) {
                      func_0x02416928(lVar4,1,0);
                      func_0x02416928(lVar3,1,0);
                      func_0x02416928(lVar2,0,0);
                      lVar1 = func_0x01824308(lVar1,_DAT_03d88dc8);
                      if ((lVar1 != 0) &&
                         (((func_0x0135cf30(lVar1,0,0), lVar5 != 0 &&
                           (func_0x02416928(lVar5,1,0), unaff_x19 != 0)) &&
                          (lVar1 = func_0x014d5558(), lVar1 != 0)))) {
                        uVar12 = 0;
                        while (*(long *)(lVar1 + 0x108) != 0) {
                          if (*(int *)(*(long *)(lVar1 + 0x108) + 0x18) <= (int)uVar12) {
                            return;
                          }
                          lVar1 = func_0x014d5558();
                          if ((lVar1 == 0) || (lVar1 = *(long *)(lVar1 + 0x108), lVar1 == 0)) break;
                          if (*(uint *)(lVar1 + 0x18) <= uVar12) {
                            func_0x01abe3a0(0);
                          }
                          lVar1 = *(long *)(*(long *)(lVar1 + 0x10) + (long)(int)uVar12 * 8 + 0x20);
                          if (lVar1 == 0) break;
                          if (((*(byte *)(_DAT_03d9a230 + 0x12f) >> 1 & 1) != 0) &&
                             (*(int *)(_DAT_03d9a230 + 0xe0) == 0)) {
                            func_0x010ec624();
                          }
                          uVar9 = func_0x01e0c504(uVar7,0);
                          func_0x022f15a8(lVar1 + 0x10,_DAT_03dd5228,uVar9,0);
                          lVar1 = func_0x014d5558();
                          if ((lVar1 == 0) || (*(long *)(lVar1 + 0x108) == 0)) break;
                          uVar12 = uVar12 + 1;
                          lVar1 = func_0x014d5558();
                          if (lVar1 == 0) break;
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
  func_0x010ec648();
  return;
}



// ===== Tactics$$GetFormationPosition @ 0x125d804 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void Tactics__GetFormationPosition(void)

{
  long lVar1;
  long lVar2;
  undefined8 uVar3;
  long lVar4;
  undefined8 uVar5;
  ulong uVar6;
  int iVar7;
  long unaff_x19;
  undefined8 *unaff_x20;
  uint uVar8;
  long unaff_x21;
  int unaff_w22;
  long unaff_x23;
  long unaff_x25;
  long unaff_x27;
  long in_stack_00000010;
  undefined8 uStack0000000000000018;
  
  lVar1 = func_0x02416858();
  if ((((lVar1 != 0) && (lVar1 = func_0x02bfbc50(lVar1,_DAT_03ddbf60,0), lVar1 != 0)) &&
      (lVar1 = func_0x0240d6cc(lVar1,0), unaff_x23 != 0)) &&
     ((lVar2 = func_0x02416858(), lVar2 != 0 &&
      (lVar2 = func_0x02bfbc50(lVar2,_DAT_03dd8ae8,0), lVar2 != 0)))) {
    lVar2 = func_0x0240d6cc(lVar2,0);
    uStack0000000000000018 = 0;
    func_0x022eec68(&uStack0000000000000018,0x7b2,1,1,0,0,0,0);
    uVar3 = func_0x012e6100(0);
    if ((unaff_x21 != 0) &&
       ((lVar4 = func_0x02416858(), lVar4 != 0 &&
        (lVar4 = func_0x02bfbc50(lVar4,_DAT_03d922a8,0), lVar4 != 0)))) {
      uVar5 = func_0x0240d6cc(lVar4,0);
      *(undefined8 *)(in_stack_00000010 + 0xd8) = uVar5;
      lVar4 = func_0x02416858();
      if ((lVar4 != 0) && (lVar4 = func_0x02bfbc50(lVar4,*unaff_x20,0), lVar4 != 0)) {
        uVar5 = func_0x0240d6cc(lVar4,0);
        *(undefined8 *)(in_stack_00000010 + 0xd0) = uVar5;
        func_0x02416928();
        if (unaff_x25 != 0) {
          func_0x02416928();
          if (unaff_w22 == 2) {
            if ((lVar2 != 0) && (lVar2 = func_0x02416858(lVar2,0), lVar2 != 0)) {
              uVar3 = func_0x02bfbc50(lVar2,_DAT_03d9a350,0);
              if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
                 (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
                func_0x010ec624(_DAT_03dcac18);
              }
              uVar6 = func_0x025dc104(uVar3,0,0);
              if ((uVar6 & 1) != 0) {
                func_0x0125d340(uVar6,uVar3);
              }
              if ((unaff_x27 != 0) && (lVar2 = func_0x02416ef0(), lVar2 != 0)) {
                func_0x02416928(lVar2,0,0);
                func_0x02416928();
                func_0x02416928();
                lVar2 = func_0x01824308();
                if ((lVar2 != 0) && (func_0x0135cf30(lVar2,1,0), lVar1 != 0)) {
                  func_0x02416928(lVar1,0,0);
                  if ((**(long **)(_DAT_03da5f30 + 0xb8) != 0) &&
                     (lVar1 = *(long *)(**(long **)(_DAT_03da5f30 + 0xb8) + 0x18), lVar1 != 0)) {
                    iVar7 = *(int *)(lVar1 + 0x18);
                    if (2 < iVar7) {
                      iVar7 = 3;
                    }
                    *(int *)(in_stack_00000010 + 0xa0) = iVar7;
                    *(undefined4 *)(in_stack_00000010 + 0xa4) = 0;
                    return;
                  }
                }
              }
            }
          }
          else {
            if (unaff_w22 != 1) {
              return;
            }
            if ((unaff_x27 != 0) && (lVar2 = func_0x02416ef0(), lVar2 != 0)) {
              func_0x02416928(lVar2,1,0);
              func_0x02416928();
              func_0x02416928();
              lVar2 = func_0x01824308();
              if ((lVar2 != 0) &&
                 (((func_0x0135cf30(lVar2,0,0), lVar1 != 0 &&
                   (func_0x02416928(lVar1,1,0), unaff_x19 != 0)) &&
                  (lVar1 = func_0x014d5558(), lVar1 != 0)))) {
                uVar8 = 0;
                while (*(long *)(lVar1 + 0x108) != 0) {
                  if (*(int *)(*(long *)(lVar1 + 0x108) + 0x18) <= (int)uVar8) {
                    return;
                  }
                  lVar1 = func_0x014d5558();
                  if ((lVar1 == 0) || (lVar1 = *(long *)(lVar1 + 0x108), lVar1 == 0)) break;
                  if (*(uint *)(lVar1 + 0x18) <= uVar8) {
                    func_0x01abe3a0(0);
                  }
                  lVar1 = *(long *)(*(long *)(lVar1 + 0x10) + (long)(int)uVar8 * 8 + 0x20);
                  if (lVar1 == 0) break;
                  if (((*(byte *)(_DAT_03d9a230 + 0x12f) >> 1 & 1) != 0) &&
                     (*(int *)(_DAT_03d9a230 + 0xe0) == 0)) {
                    func_0x010ec624();
                  }
                  uVar5 = func_0x01e0c504(uVar3,0);
                  func_0x022f15a8(lVar1 + 0x10,_DAT_03dd5228,uVar5,0);
                  lVar1 = func_0x014d5558();
                  if ((lVar1 == 0) || (*(long *)(lVar1 + 0x108) == 0)) break;
                  uVar8 = uVar8 + 1;
                  lVar1 = func_0x014d5558();
                  if (lVar1 == 0) break;
                }
              }
            }
          }
        }
      }
    }
  }
  func_0x010ec648();
  return;
}



// ===== Tactics$$GetRoleThreat @ 0x125d8c4 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void Tactics__GetRoleThreat(undefined8 *param_1,undefined8 param_2)

{
  long lVar1;
  undefined8 uVar2;
  ulong uVar3;
  int iVar4;
  long unaff_x19;
  undefined8 *unaff_x20;
  uint uVar5;
  int unaff_w22;
  long unaff_x24;
  long unaff_x25;
  long unaff_x27;
  long unaff_x28;
  long in_stack_00000010;
  
  lVar1 = func_0x02bfbc50(param_2,*param_1,0);
  if (lVar1 != 0) {
    uVar2 = func_0x0240d6cc(lVar1,0);
    *(undefined8 *)(in_stack_00000010 + 0xd8) = uVar2;
    lVar1 = func_0x02416858();
    if ((lVar1 != 0) && (lVar1 = func_0x02bfbc50(lVar1,*unaff_x20,0), lVar1 != 0)) {
      uVar2 = func_0x0240d6cc(lVar1,0);
      *(undefined8 *)(in_stack_00000010 + 0xd0) = uVar2;
      func_0x02416928();
      if (unaff_x25 != 0) {
        func_0x02416928();
        if (unaff_w22 == 2) {
          if ((unaff_x28 != 0) && (lVar1 = func_0x02416858(), lVar1 != 0)) {
            uVar2 = func_0x02bfbc50(lVar1,_DAT_03d9a350,0);
            if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
               (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
              func_0x010ec624(_DAT_03dcac18);
            }
            uVar3 = func_0x025dc104(uVar2,0,0);
            if ((uVar3 & 1) != 0) {
              func_0x0125d340(uVar3,uVar2);
            }
            if ((unaff_x27 != 0) && (lVar1 = func_0x02416ef0(), lVar1 != 0)) {
              func_0x02416928(lVar1,0,0);
              func_0x02416928();
              func_0x02416928();
              lVar1 = func_0x01824308();
              if ((lVar1 != 0) && (func_0x0135cf30(lVar1,1,0), unaff_x24 != 0)) {
                func_0x02416928();
                if ((**(long **)(_DAT_03da5f30 + 0xb8) != 0) &&
                   (lVar1 = *(long *)(**(long **)(_DAT_03da5f30 + 0xb8) + 0x18), lVar1 != 0)) {
                  iVar4 = *(int *)(lVar1 + 0x18);
                  if (2 < iVar4) {
                    iVar4 = 3;
                  }
                  *(int *)(in_stack_00000010 + 0xa0) = iVar4;
                  *(undefined4 *)(in_stack_00000010 + 0xa4) = 0;
                  return;
                }
              }
            }
          }
        }
        else {
          if (unaff_w22 != 1) {
            return;
          }
          if ((unaff_x27 != 0) && (lVar1 = func_0x02416ef0(), lVar1 != 0)) {
            func_0x02416928(lVar1,1,0);
            func_0x02416928();
            func_0x02416928();
            lVar1 = func_0x01824308();
            if ((lVar1 != 0) &&
               (((func_0x0135cf30(lVar1,0,0), unaff_x24 != 0 && (func_0x02416928(), unaff_x19 != 0))
                && (lVar1 = func_0x014d5558(), lVar1 != 0)))) {
              uVar5 = 0;
              while (*(long *)(lVar1 + 0x108) != 0) {
                if (*(int *)(*(long *)(lVar1 + 0x108) + 0x18) <= (int)uVar5) {
                  return;
                }
                lVar1 = func_0x014d5558();
                if ((lVar1 == 0) || (lVar1 = *(long *)(lVar1 + 0x108), lVar1 == 0)) break;
                if (*(uint *)(lVar1 + 0x18) <= uVar5) {
                  func_0x01abe3a0(0);
                }
                lVar1 = *(long *)(*(long *)(lVar1 + 0x10) + (long)(int)uVar5 * 8 + 0x20);
                if (lVar1 == 0) break;
                if (((*(byte *)(_DAT_03d9a230 + 0x12f) >> 1 & 1) != 0) &&
                   (*(int *)(_DAT_03d9a230 + 0xe0) == 0)) {
                  func_0x010ec624();
                }
                uVar2 = func_0x01e0c504();
                func_0x022f15a8(lVar1 + 0x10,_DAT_03dd5228,uVar2,0);
                lVar1 = func_0x014d5558();
                if ((lVar1 == 0) || (*(long *)(lVar1 + 0x108) == 0)) break;
                uVar5 = uVar5 + 1;
                lVar1 = func_0x014d5558();
                if (lVar1 == 0) break;
              }
            }
          }
        }
      }
    }
  }
  func_0x010ec648();
  return;
}



// ===== Tactics$$GetTacticalPosFromPosition @ 0x125d8e8 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void Tactics__GetTacticalPosFromPosition(void)

{
  long lVar1;
  undefined8 uVar2;
  ulong uVar3;
  int iVar4;
  long unaff_x19;
  undefined8 *unaff_x20;
  uint uVar5;
  int unaff_w22;
  long unaff_x24;
  long unaff_x25;
  long unaff_x27;
  long unaff_x28;
  long in_stack_00000010;
  
  lVar1 = func_0x02416858();
  if ((lVar1 != 0) && (lVar1 = func_0x02bfbc50(lVar1,*unaff_x20,0), lVar1 != 0)) {
    uVar2 = func_0x0240d6cc(lVar1,0);
    *(undefined8 *)(in_stack_00000010 + 0xd0) = uVar2;
    func_0x02416928();
    if (unaff_x25 != 0) {
      func_0x02416928();
      if (unaff_w22 == 2) {
        if ((unaff_x28 != 0) && (lVar1 = func_0x02416858(), lVar1 != 0)) {
          uVar2 = func_0x02bfbc50(lVar1,_DAT_03d9a350,0);
          if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03dcac18);
          }
          uVar3 = func_0x025dc104(uVar2,0,0);
          if ((uVar3 & 1) != 0) {
            func_0x0125d340(uVar3,uVar2);
          }
          if ((unaff_x27 != 0) && (lVar1 = func_0x02416ef0(), lVar1 != 0)) {
            func_0x02416928(lVar1,0,0);
            func_0x02416928();
            func_0x02416928();
            lVar1 = func_0x01824308();
            if ((lVar1 != 0) && (func_0x0135cf30(lVar1,1,0), unaff_x24 != 0)) {
              func_0x02416928();
              if ((**(long **)(_DAT_03da5f30 + 0xb8) != 0) &&
                 (lVar1 = *(long *)(**(long **)(_DAT_03da5f30 + 0xb8) + 0x18), lVar1 != 0)) {
                iVar4 = *(int *)(lVar1 + 0x18);
                if (2 < iVar4) {
                  iVar4 = 3;
                }
                *(int *)(in_stack_00000010 + 0xa0) = iVar4;
                *(undefined4 *)(in_stack_00000010 + 0xa4) = 0;
                return;
              }
            }
          }
        }
      }
      else {
        if (unaff_w22 != 1) {
          return;
        }
        if ((unaff_x27 != 0) && (lVar1 = func_0x02416ef0(), lVar1 != 0)) {
          func_0x02416928(lVar1,1,0);
          func_0x02416928();
          func_0x02416928();
          lVar1 = func_0x01824308();
          if ((lVar1 != 0) &&
             (((func_0x0135cf30(lVar1,0,0), unaff_x24 != 0 && (func_0x02416928(), unaff_x19 != 0))
              && (lVar1 = func_0x014d5558(), lVar1 != 0)))) {
            uVar5 = 0;
            while (*(long *)(lVar1 + 0x108) != 0) {
              if (*(int *)(*(long *)(lVar1 + 0x108) + 0x18) <= (int)uVar5) {
                return;
              }
              lVar1 = func_0x014d5558();
              if ((lVar1 == 0) || (lVar1 = *(long *)(lVar1 + 0x108), lVar1 == 0)) break;
              if (*(uint *)(lVar1 + 0x18) <= uVar5) {
                func_0x01abe3a0(0);
              }
              lVar1 = *(long *)(*(long *)(lVar1 + 0x10) + (long)(int)uVar5 * 8 + 0x20);
              if (lVar1 == 0) break;
              if (((*(byte *)(_DAT_03d9a230 + 0x12f) >> 1 & 1) != 0) &&
                 (*(int *)(_DAT_03d9a230 + 0xe0) == 0)) {
                func_0x010ec624();
              }
              uVar2 = func_0x01e0c504();
              func_0x022f15a8(lVar1 + 0x10,_DAT_03dd5228,uVar2,0);
              lVar1 = func_0x014d5558();
              if ((lVar1 == 0) || (*(long *)(lVar1 + 0x108) == 0)) break;
              uVar5 = uVar5 + 1;
              lVar1 = func_0x014d5558();
              if (lVar1 == 0) break;
            }
          }
        }
      }
    }
  }
  func_0x010ec648();
  return;
}



// ===== Tactics$$GetRoleName @ 0x125da88 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void Tactics__GetRoleName(undefined8 param_1,undefined8 param_2)

{
  long lVar1;
  undefined8 uVar2;
  long unaff_x19;
  uint uVar3;
  long unaff_x24;
  
  func_0x02416928(param_1,param_2,0);
  func_0x02416928();
  func_0x02416928();
  lVar1 = func_0x01824308();
  if ((((lVar1 != 0) && (func_0x0135cf30(lVar1,0,0), unaff_x24 != 0)) &&
      (func_0x02416928(), unaff_x19 != 0)) && (lVar1 = func_0x014d5558(), lVar1 != 0)) {
    uVar3 = 0;
    while (*(long *)(lVar1 + 0x108) != 0) {
      if (*(int *)(*(long *)(lVar1 + 0x108) + 0x18) <= (int)uVar3) {
        return;
      }
      lVar1 = func_0x014d5558();
      if ((lVar1 == 0) || (lVar1 = *(long *)(lVar1 + 0x108), lVar1 == 0)) break;
      if (*(uint *)(lVar1 + 0x18) <= uVar3) {
        func_0x01abe3a0(0);
      }
      lVar1 = *(long *)(*(long *)(lVar1 + 0x10) + (long)(int)uVar3 * 8 + 0x20);
      if (lVar1 == 0) break;
      if (((*(byte *)(_DAT_03d9a230 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03d9a230 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar2 = func_0x01e0c504();
      func_0x022f15a8(lVar1 + 0x10,_DAT_03dd5228,uVar2,0);
      lVar1 = func_0x014d5558();
      if ((lVar1 == 0) || (*(long *)(lVar1 + 0x108) == 0)) break;
      uVar3 = uVar3 + 1;
      lVar1 = func_0x014d5558();
      if (lVar1 == 0) break;
    }
  }
  func_0x010ec648();
  return;
}



// ===== Tactics$$GetRoleSpriteName @ 0x125db14 =====

void Tactics__GetRoleSpriteName(long param_1)

{
  long lVar1;
  undefined8 uVar2;
  uint unaff_w21;
  long *unaff_x22;
  undefined8 *unaff_x23;
  
  while (param_1 != 0) {
    if (*(int *)(param_1 + 0x18) <= (int)unaff_w21) {
      return;
    }
    lVar1 = func_0x014d5558();
    if ((lVar1 == 0) || (lVar1 = *(long *)(lVar1 + 0x108), lVar1 == 0)) break;
    if (*(uint *)(lVar1 + 0x18) <= unaff_w21) {
      func_0x01abe3a0(0);
    }
    lVar1 = *(long *)(*(long *)(lVar1 + 0x10) + (long)(int)unaff_w21 * 8 + 0x20);
    if (lVar1 == 0) break;
    if (((*(byte *)(*unaff_x22 + 0x12f) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xe0) == 0)) {
      func_0x010ec624();
    }
    uVar2 = func_0x01e0c504();
    func_0x022f15a8(lVar1 + 0x10,*unaff_x23,uVar2,0);
    lVar1 = func_0x014d5558();
    if ((lVar1 == 0) || (*(long *)(lVar1 + 0x108) == 0)) break;
    unaff_w21 = unaff_w21 + 1;
    lVar1 = func_0x014d5558();
    if (lVar1 == 0) break;
    param_1 = *(long *)(lVar1 + 0x108);
  }
  func_0x010ec648();
  return;
}



// ===== Tactics$$GetMarkingPosPriority @ 0x125db7c =====

void Tactics__GetMarkingPosPriority(void)

{
  undefined8 uVar1;
  long lVar2;
  long unaff_x20;
  uint unaff_w21;
  long *unaff_x22;
  undefined8 *unaff_x23;
  
  while( true ) {
    uVar1 = func_0x01e0c504();
    func_0x022f15a8(unaff_x20,*unaff_x23,uVar1,0);
    lVar2 = func_0x014d5558();
    if ((lVar2 == 0) || (*(long *)(lVar2 + 0x108) == 0)) break;
    unaff_w21 = unaff_w21 + 1;
    lVar2 = func_0x014d5558();
    if ((lVar2 == 0) || (*(long *)(lVar2 + 0x108) == 0)) break;
    if (*(int *)(*(long *)(lVar2 + 0x108) + 0x18) <= (int)unaff_w21) {
      return;
    }
    lVar2 = func_0x014d5558();
    if ((lVar2 == 0) || (lVar2 = *(long *)(lVar2 + 0x108), lVar2 == 0)) break;
    if (*(uint *)(lVar2 + 0x18) <= unaff_w21) {
      func_0x01abe3a0(0);
    }
    lVar2 = *(long *)(*(long *)(lVar2 + 0x10) + (long)(int)unaff_w21 * 8 + 0x20);
    if (lVar2 == 0) break;
    unaff_x20 = lVar2 + 0x10;
    if (((*(byte *)(*unaff_x22 + 0x12f) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xe0) == 0)) {
      func_0x010ec624();
    }
  }
  func_0x010ec648();
  return;
}



// ===== Tactics$$.ctor @ 0x125dc50 =====

/* WARNING: Possible PIC construction at 0x0125de00: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0125de04) */
/* WARNING: Removing unreachable block (ram,0x0125de14) */
/* WARNING: Removing unreachable block (ram,0x0125de38) */
/* WARNING: Removing unreachable block (ram,0x0125de58) */
/* WARNING: Removing unreachable block (ram,0x0125de70) */
/* WARNING: Removing unreachable block (ram,0x0125dec0) */
/* WARNING: Removing unreachable block (ram,0x0125dec8) */
/* WARNING: Removing unreachable block (ram,0x0125ded0) */
/* WARNING: Removing unreachable block (ram,0x0125de18) */
/* WARNING: Removing unreachable block (ram,0x025db6a0) */
/* WARNING: Removing unreachable block (ram,0x025db6c4) */
/* WARNING: Removing unreachable block (ram,0x025db6dc) */
/* WARNING: Removing unreachable block (ram,0x025db6f0) */
/* WARNING: Removing unreachable block (ram,0x025db6f8) */
/* WARNING: Removing unreachable block (ram,0x025db6fc) */
/* WARNING: Removing unreachable block (ram,0x025db708) */
/* WARNING: Removing unreachable block (ram,0x025db71c) */
/* WARNING: Removing unreachable block (ram,0x0125de08) */
/* WARNING: Removing unreachable block (ram,0x025db518) */
/* WARNING: Removing unreachable block (ram,0x025db51c) */
/* WARNING: Removing unreachable block (ram,0x025db550) */
/* WARNING: Removing unreachable block (ram,0x025db564) */
/* WARNING: Removing unreachable block (ram,0x025db56c) */
/* WARNING: Removing unreachable block (ram,0x025db570) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulong Tactics___ctor(undefined8 *param_1,undefined8 param_2)

{
  uint uVar1;
  undefined8 uVar2;
  ulong uVar3;
  long lVar4;
  undefined8 *puVar5;
  long *plVar6;
  undefined8 uVar7;
  ulong uVar8;
  undefined8 uVar9;
  long extraout_x1;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  int iVar14;
  long lVar15;
  undefined8 *extraout_x8;
  long lVar16;
  long unaff_x19;
  ulong unaff_x20;
  undefined8 *unaff_x21;
  undefined8 *unaff_x22;
  ulong unaff_x23;
  ulong uVar17;
  undefined1 auVar18 [16];
  undefined1 auVar19 [16];
  undefined8 *in_stack_00000000;
  undefined8 uStack_188;
  undefined8 uStack_180;
  undefined8 uStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
  undefined1 ***pppuStack_150;
  undefined *puStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined1 **ppuStack_f0;
  undefined *puStack_e8;
  ulong uStack_e0;
  undefined8 *puStack_d0;
  undefined8 *puStack_c8;
  undefined8 uStack_c0;
  ulong uStack_b8;
  undefined1 *puStack_b0;
  undefined *puStack_a8;
  undefined1 ***pppuStack_a0;
  undefined *puStack_98;
  undefined8 uStack_90;
  undefined1 **ppuStack_80;
  undefined *puStack_78;
  undefined1 *puStack_40;
  undefined *puStack_38;
  undefined1 auStack_6 [6];
  
  func_0x02835ff4(param_2,*param_1);
  if (unaff_x19 == 0) {
    func_0x010ec648();
    if ((bRam0000000003d70284 & 1) == 0) {
      func_0x010ec578(0x7646);
      bRam0000000003d70284 = 1;
    }
    lVar4 = extraout_x1;
    if ((extraout_x1 != 0) && (lVar15 = func_0x02c70198(extraout_x1,0), lVar15 != 0)) {
      uVar7 = func_0x02c6f354(lVar15,0);
      plVar6 = (long *)func_0x014853dc(uVar7,0);
      if (((*(byte *)(_DAT_03d886a8 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03d886a8 + 0xe0) == 0)) {
        func_0x010ec624(_DAT_03d886a8);
      }
      uVar3 = func_0x01488a58(plVar6,0,0);
      if ((uVar3 & 1) == 0) {
        return uVar3;
      }
      lVar4 = 0;
      if (plVar6 != (long *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x0125dd4c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        uVar3 = (**(code **)(*plVar6 + 0x1a0))
                          (plVar6,_DAT_03dd0480,*(undefined8 *)(*plVar6 + 0x1a8));
        return uVar3;
      }
    }
    uVar7 = func_0x010ec648();
    puStack_40 = (undefined1 *)0x3d70000;
    puStack_38 = (undefined *)lVar4;
    if ((bRam0000000003d70285 & 1) == 0) {
      func_0x010ec578(0x76bf);
      bRam0000000003d70285 = 1;
    }
    uVar9 = _DAT_03d985d0;
    uVar2 = func_0x0182593c(_DAT_03dbdb58,_DAT_03db4fb0);
    lVar4 = func_0x0124e0f4(uVar7,uVar2,uVar9);
    if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0))
    {
      func_0x010ec624(_DAT_03dcac18);
    }
    if ((bRam0000000003d7c17b & 1) == 0) {
      func_0x010ec578(0x7ff6,0,0);
      bRam0000000003d7c17b = 1;
    }
    if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    if ((bRam0000000003d7c12b & 1) == 0) {
      func_0x010ec578(0x7fe2);
      bRam0000000003d7c12b = 1;
    }
    if (lVar4 == 0) {
      uVar1 = 1;
    }
    else {
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar1 = func_0x025db604(lVar4);
      uVar1 = uVar1 ^ 1;
    }
    return (ulong)(uVar1 & 1);
  }
  if (unaff_x19 != 0) {
                    /* WARNING: Could not recover jumptable at 0x02836b44. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    uVar3 = (*(code *)**(undefined8 **)(*(long *)(_DAT_03dca538[3] + 0xc0) + 0x90))();
    return uVar3;
  }
  puVar10 = _DAT_03d9d180;
  puVar12 = _DAT_03dca538;
  lVar4 = func_0x010ec648();
  if (lVar4 != 0) {
                    /* WARNING: Could not recover jumptable at 0x02836b68. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    uVar3 = (*(code *)**(undefined8 **)(*(long *)(puVar12[3] + 0xc0) + 0x40))();
    return uVar3;
  }
  puVar5 = (undefined8 *)func_0x010ec648();
  puVar11 = puVar10;
  puVar13 = puVar12;
  if (puVar5 == (undefined8 *)0x0) {
code_r0x02836c1c:
    func_0x010ec648();
  }
  else {
    puVar11 = *(undefined8 **)(*(long *)(puVar12[3] + 0xc0) + 0x88);
    uVar1 = (*(code *)*puVar11)();
    if ((int)uVar1 < 0) {
      return 0;
    }
    unaff_x20 = (ulong)uVar1;
    plVar6 = (long *)(*(code *)**(undefined8 **)(*(long *)(puVar12[3] + 0xc0) + 0x98))();
    lVar4 = puVar5[3];
    in_stack_00000000 = puVar10;
    unaff_x21 = puVar5;
    unaff_x22 = puVar12;
    if (lVar4 == 0) goto code_r0x02836c1c;
    if (uVar1 < *(uint *)(lVar4 + 0x18)) {
      if (plVar6 != (long *)0x0) {
        uVar3 = (**(code **)(*plVar6 + 0x1b0))
                          (plVar6,*(undefined8 *)(lVar4 + (long)(int)uVar1 * 0x18 + 0x30),puVar10,
                           *(undefined8 *)(*plVar6 + 0x1b8));
        if ((uVar3 & 1) == 0) {
          return 0;
        }
        return 1;
      }
      goto code_r0x02836c1c;
    }
  }
  auVar19._8_8_ = in_stack_00000000;
  auVar19._0_8_ = unaff_x20;
  uVar7 = func_0x010ec670();
  auVar18 = func_0x010ec614(uVar7,0);
  lVar4 = auVar18._0_8_;
  puStack_38 = &UNK_02836c2c;
  puVar12 = puVar11;
  puVar10 = puVar13;
  puStack_40 = auStack_6 + -10;
  if (lVar4 != 0) {
    puVar12 = *(undefined8 **)(*(long *)(puVar13[3] + 0xc0) + 0x88);
    uVar1 = (*(code *)*puVar12)();
    if ((int)uVar1 < 0) {
      return 0;
    }
    unaff_x23 = (ulong)uVar1;
    plVar6 = (long *)(*(code *)**(undefined8 **)(*(long *)(puVar13[3] + 0xc0) + 0x98))();
    lVar15 = *(long *)(lVar4 + 0x18);
    unaff_x21 = puVar13;
    unaff_x22 = puVar11;
    auVar19 = auVar18;
    if (lVar15 != 0) {
      if (*(uint *)(lVar15 + 0x18) <= uVar1) goto code_r0x02836cfc;
      if (plVar6 != (long *)0x0) {
        uVar3 = (**(code **)(*plVar6 + 0x1b0))
                          (plVar6,*(undefined8 *)(lVar15 + (long)(int)uVar1 * 0x18 + 0x30),puVar11,
                           *(undefined8 *)(*plVar6 + 0x1b8));
        if ((uVar3 & 1) == 0) {
          return 0;
        }
        (*(code *)**(undefined8 **)(*(long *)(puVar13[3] + 0xc0) + 0xb0))(lVar4,auVar18._8_8_);
        return 1;
      }
    }
  }
  func_0x010ec648();
code_r0x02836cfc:
  uVar9 = auVar19._8_8_;
  uVar2 = auVar19._0_8_;
  uVar7 = func_0x010ec670();
  uVar8 = func_0x010ec614(uVar7,0);
  puStack_78 = &UNK_02836d08;
  pppuStack_a0 = &ppuStack_80;
  uVar3 = uVar8;
  if (0 < *(int *)(uVar8 + 0x20)) {
    lVar4 = *(long *)(uVar8 + 0x10);
    uStack_90 = uVar9;
    ppuStack_80 = &puStack_40;
    if (lVar4 != 0) {
      uVar3 = 0;
      do {
        if ((long)(int)*(uint *)(lVar4 + 0x18) <= (long)uVar3) goto code_r0x02836d60;
        if (*(uint *)(lVar4 + 0x18) <= uVar3) {
          uVar7 = func_0x010ec670();
          lVar4 = func_0x010ec614(uVar7,0);
          puStack_98 = &UNK_02836da0;
          if (lVar4 != 0) {
            uVar3 = (*(code *)**(undefined8 **)(*(long *)(puVar12[3] + 0xc0) + 0x88))();
            return (ulong)((uint)(uVar3 >> 0x1f) & 1 ^ 1);
          }
          auVar19 = func_0x010ec648();
          lVar4 = auVar19._0_8_;
          puStack_a8 = &UNK_02836dd4;
          uStack_e0 = unaff_x23;
          puStack_d0 = unaff_x22;
          puStack_c8 = unaff_x21;
          uStack_c0 = uVar2;
          uStack_b8 = uVar8;
          if (auVar19._8_8_ == (undefined8 *)0x0) {
            if (*(int *)(lVar4 + 0x20) < 1) {
              return 0;
            }
            lVar15 = *(long *)(lVar4 + 0x18);
            puStack_b0 = (undefined1 *)&pppuStack_a0;
            if (lVar15 != 0) {
              uVar3 = 0;
              plVar6 = (long *)(lVar15 + 0x30);
              while (puStack_b0 = (undefined1 *)&pppuStack_a0, uVar3 < *(uint *)(lVar15 + 0x18)) {
                if ((-1 < (int)plVar6[-2]) && (*plVar6 == 0)) {
                  return 1;
                }
                uVar3 = uVar3 + 1;
                plVar6 = plVar6 + 3;
                if ((long)*(int *)(lVar4 + 0x20) <= (long)uVar3) {
                  return 0;
                }
              }
              goto code_r0x02836ee8;
            }
            goto code_r0x02836ee4;
          }
          puStack_b0 = (undefined1 *)&pppuStack_a0;
          plVar6 = (long *)(*(code *)**(undefined8 **)(*(long *)(puVar12[3] + 0xc0) + 0x98))();
          iVar14 = *(int *)(lVar4 + 0x20);
          if (iVar14 < 1) {
            return 0;
          }
          lVar15 = 0;
          uVar3 = 0;
          goto code_r0x02836e20;
        }
        *(undefined4 *)(lVar4 + uVar3 * 4 + 0x20) = 0xffffffff;
        lVar4 = *(long *)(uVar8 + 0x10);
        uVar3 = uVar3 + 1;
      } while (lVar4 != 0);
    }
    func_0x010ec648();
code_r0x02836d60:
    uVar3 = func_0x020f2b50(*(undefined8 *)(uVar8 + 0x18),0,*(undefined4 *)(uVar8 + 0x20),0);
    *(undefined8 *)(uVar8 + 0x28) = 0xffffffff;
    *(undefined4 *)(uVar8 + 0x20) = 0;
    *(int *)(uVar8 + 0x24) = *(int *)(uVar8 + 0x24) + 1;
  }
  return uVar3;
code_r0x02836e20:
  lVar16 = *(long *)(lVar4 + 0x18);
  if (lVar16 == 0) goto code_r0x02836ee4;
  if (*(uint *)(lVar16 + 0x18) <= uVar3) goto code_r0x02836ee8;
  if (-1 < *(int *)(lVar16 + lVar15 + 0x20)) {
    if (plVar6 == (long *)0x0) goto code_r0x02836ee4;
    puVar10 = *(undefined8 **)(*plVar6 + 0x1b8);
    puVar12 = auVar19._8_8_;
    uVar8 = (**(code **)(*plVar6 + 0x1b0))(plVar6,*(undefined8 *)(lVar16 + lVar15 + 0x30));
    if ((uVar8 & 1) != 0) {
      return 1;
    }
    iVar14 = *(int *)(lVar4 + 0x20);
  }
  uVar3 = uVar3 + 1;
  lVar15 = lVar15 + 0x18;
  if ((long)iVar14 <= (long)uVar3) {
    return 0;
  }
  goto code_r0x02836e20;
code_r0x02836ee4:
  func_0x010ec648();
code_r0x02836ee8:
  uVar7 = func_0x010ec670();
  auVar19 = func_0x010ec614(uVar7,0);
  lVar15 = auVar19._8_8_;
  lVar4 = auVar19._0_8_;
  puStack_e8 = &UNK_02836ef4;
  uVar3 = (ulong)puVar12 & 0xffffffff;
  uVar1 = (uint)puVar12;
  ppuStack_f0 = &puStack_b0;
  if ((bRam0000000003d7db46 & 1) == 0) {
    func_0x010ec578(0x3270);
    bRam0000000003d7db46 = 1;
  }
  if (lVar15 != 0) {
    if (((int)uVar1 < 0) || (*(int *)(lVar15 + 0x18) < (int)uVar1)) {
code_r0x02837024:
      uStack_140 = CONCAT44(uStack_140._4_4_,uVar1);
      uVar7 = func_0x010ec634(_DAT_03de08a8,&uStack_140);
      uVar9 = func_0x010ec640(_DAT_03de0000);
      func_0x020f1df8(uVar9,_DAT_03deea38,uVar7,_DAT_03dd5760,0);
      func_0x010ec614(uVar9,_DAT_03dd0ce0);
    }
    else if (lVar4 != 0) {
      uVar8 = (*(code *)**(undefined8 **)(*(long *)(puVar10[3] + 0xc0) + 0xc0))(lVar4);
      if ((int)(*(int *)(lVar15 + 0x18) - uVar1) < (int)uVar8) {
        uVar7 = func_0x010ec640(_DAT_03dcad90);
        func_0x020eb87c(uVar7,_DAT_03dc4c00,0);
        goto code_r0x028370e8;
      }
      iVar14 = *(int *)(lVar4 + 0x20);
      if (iVar14 < 1) {
        return uVar8;
      }
      lVar4 = *(long *)(lVar4 + 0x18);
      if (lVar4 != 0) {
        uVar17 = 0;
        puVar12 = (undefined8 *)(lVar4 + 0x30);
        while (uVar1 = (uint)uVar3, uVar17 < *(uint *)(lVar4 + 0x18)) {
          if (-1 < *(int *)(puVar12 + -2)) {
            uStack_140 = 0;
            uStack_138 = 0;
            uVar8 = func_0x01aa1664(&uStack_140,puVar12[-1],*puVar12,
                                    *(undefined8 *)(*(long *)(puVar10[3] + 0xc0) + 0xd0));
            if (*(uint *)(lVar15 + 0x18) <= uVar1) break;
            lVar16 = lVar15 + (long)(int)uVar1 * 0x10;
            uVar3 = (ulong)(uVar1 + 1);
            *(undefined8 *)(lVar16 + 0x28) = uStack_138;
            *(undefined8 *)(lVar16 + 0x20) = uStack_140;
          }
          uVar17 = uVar17 + 1;
          puVar12 = puVar12 + 3;
          if ((long)iVar14 <= (long)uVar17) {
            return uVar8;
          }
        }
        uVar7 = func_0x010ec670();
        func_0x010ec614(uVar7,0);
        goto code_r0x02837024;
      }
    }
    func_0x010ec648();
  }
  uVar7 = func_0x010ec640(_DAT_03dde620);
  func_0x020eafec(uVar7,_DAT_03df75a8,0);
code_r0x028370e8:
  auVar19 = func_0x010ec614(uVar7,_DAT_03dd0ce0);
  uStack_168 = 0;
  puStack_148 = &UNK_028370fc;
  uStack_170 = 0;
  uStack_178 = 0;
  uStack_180 = 0;
  uStack_188 = 0;
  uStack_160 = uVar7;
  pppuStack_150 = &ppuStack_f0;
  uVar3 = func_0x01ad5e5c(&uStack_188,auVar19._0_8_,2,
                          *(undefined8 *)(*(long *)(*(long *)(auVar19._8_8_ + 0x18) + 0xc0) + 0xe0))
  ;
  extraout_x8[4] = uStack_168;
  extraout_x8[1] = uStack_180;
  *extraout_x8 = uStack_188;
  extraout_x8[3] = uStack_170;
  extraout_x8[2] = uStack_178;
  return uVar3;
}



// ===== Tactics$$.cctor @ 0x125dc58 =====

/* WARNING: Possible PIC construction at 0x0125de00: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0125de04) */
/* WARNING: Removing unreachable block (ram,0x0125de14) */
/* WARNING: Removing unreachable block (ram,0x0125de38) */
/* WARNING: Removing unreachable block (ram,0x0125de58) */
/* WARNING: Removing unreachable block (ram,0x0125de70) */
/* WARNING: Removing unreachable block (ram,0x0125dec0) */
/* WARNING: Removing unreachable block (ram,0x0125dec8) */
/* WARNING: Removing unreachable block (ram,0x0125ded0) */
/* WARNING: Removing unreachable block (ram,0x0125de18) */
/* WARNING: Removing unreachable block (ram,0x025db6a0) */
/* WARNING: Removing unreachable block (ram,0x025db6c4) */
/* WARNING: Removing unreachable block (ram,0x025db6dc) */
/* WARNING: Removing unreachable block (ram,0x025db6f0) */
/* WARNING: Removing unreachable block (ram,0x025db6f8) */
/* WARNING: Removing unreachable block (ram,0x025db6fc) */
/* WARNING: Removing unreachable block (ram,0x025db708) */
/* WARNING: Removing unreachable block (ram,0x025db71c) */
/* WARNING: Removing unreachable block (ram,0x0125de08) */
/* WARNING: Removing unreachable block (ram,0x025db518) */
/* WARNING: Removing unreachable block (ram,0x025db51c) */
/* WARNING: Removing unreachable block (ram,0x025db550) */
/* WARNING: Removing unreachable block (ram,0x025db564) */
/* WARNING: Removing unreachable block (ram,0x025db56c) */
/* WARNING: Removing unreachable block (ram,0x025db570) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulong Tactics___cctor(void)

{
  uint uVar1;
  undefined8 uVar2;
  ulong uVar3;
  long lVar4;
  undefined8 *puVar5;
  long *plVar6;
  undefined8 uVar7;
  ulong uVar8;
  undefined8 uVar9;
  long extraout_x1;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  int iVar14;
  long lVar15;
  undefined8 *extraout_x8;
  long lVar16;
  long unaff_x19;
  ulong unaff_x20;
  undefined8 *unaff_x21;
  undefined8 *unaff_x22;
  ulong unaff_x23;
  ulong uVar17;
  undefined1 auVar18 [16];
  undefined1 auVar19 [16];
  undefined8 *in_stack_00000000;
  undefined8 uStack_188;
  undefined8 uStack_180;
  undefined8 uStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
  undefined1 ***pppuStack_150;
  undefined *puStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined1 **ppuStack_f0;
  undefined *puStack_e8;
  ulong uStack_e0;
  undefined8 *puStack_d0;
  undefined8 *puStack_c8;
  undefined8 uStack_c0;
  ulong uStack_b8;
  undefined1 *puStack_b0;
  undefined *puStack_a8;
  undefined1 ***pppuStack_a0;
  undefined *puStack_98;
  undefined8 uStack_90;
  undefined1 **ppuStack_80;
  undefined *puStack_78;
  undefined1 *puStack_40;
  undefined *puStack_38;
  undefined1 auStack_6 [6];
  
  if (unaff_x19 == 0) {
    func_0x010ec648();
    if ((bRam0000000003d70284 & 1) == 0) {
      func_0x010ec578(0x7646);
      bRam0000000003d70284 = 1;
    }
    lVar4 = extraout_x1;
    if ((extraout_x1 != 0) && (lVar15 = func_0x02c70198(extraout_x1,0), lVar15 != 0)) {
      uVar7 = func_0x02c6f354(lVar15,0);
      plVar6 = (long *)func_0x014853dc(uVar7,0);
      if (((*(byte *)(_DAT_03d886a8 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03d886a8 + 0xe0) == 0)) {
        func_0x010ec624(_DAT_03d886a8);
      }
      uVar3 = func_0x01488a58(plVar6,0,0);
      if ((uVar3 & 1) == 0) {
        return uVar3;
      }
      lVar4 = 0;
      if (plVar6 != (long *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x0125dd4c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        uVar3 = (**(code **)(*plVar6 + 0x1a0))
                          (plVar6,_DAT_03dd0480,*(undefined8 *)(*plVar6 + 0x1a8));
        return uVar3;
      }
    }
    uVar7 = func_0x010ec648();
    puStack_40 = (undefined1 *)0x3d70000;
    puStack_38 = (undefined *)lVar4;
    if ((bRam0000000003d70285 & 1) == 0) {
      func_0x010ec578(0x76bf);
      bRam0000000003d70285 = 1;
    }
    uVar9 = _DAT_03d985d0;
    uVar2 = func_0x0182593c(_DAT_03dbdb58,_DAT_03db4fb0);
    lVar4 = func_0x0124e0f4(uVar7,uVar2,uVar9);
    if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0))
    {
      func_0x010ec624(_DAT_03dcac18);
    }
    if ((bRam0000000003d7c17b & 1) == 0) {
      func_0x010ec578(0x7ff6,0,0);
      bRam0000000003d7c17b = 1;
    }
    if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    if ((bRam0000000003d7c12b & 1) == 0) {
      func_0x010ec578(0x7fe2);
      bRam0000000003d7c12b = 1;
    }
    if (lVar4 == 0) {
      uVar1 = 1;
    }
    else {
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar1 = func_0x025db604(lVar4);
      uVar1 = uVar1 ^ 1;
    }
    return (ulong)(uVar1 & 1);
  }
  if (unaff_x19 != 0) {
                    /* WARNING: Could not recover jumptable at 0x02836b44. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    uVar3 = (*(code *)**(undefined8 **)(*(long *)(_DAT_03dca538[3] + 0xc0) + 0x90))();
    return uVar3;
  }
  puVar10 = _DAT_03d9d180;
  puVar12 = _DAT_03dca538;
  lVar4 = func_0x010ec648();
  if (lVar4 != 0) {
                    /* WARNING: Could not recover jumptable at 0x02836b68. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    uVar3 = (*(code *)**(undefined8 **)(*(long *)(puVar12[3] + 0xc0) + 0x40))();
    return uVar3;
  }
  puVar5 = (undefined8 *)func_0x010ec648();
  puVar11 = puVar10;
  puVar13 = puVar12;
  if (puVar5 == (undefined8 *)0x0) {
code_r0x02836c1c:
    func_0x010ec648();
  }
  else {
    puVar11 = *(undefined8 **)(*(long *)(puVar12[3] + 0xc0) + 0x88);
    uVar1 = (*(code *)*puVar11)();
    if ((int)uVar1 < 0) {
      return 0;
    }
    unaff_x20 = (ulong)uVar1;
    plVar6 = (long *)(*(code *)**(undefined8 **)(*(long *)(puVar12[3] + 0xc0) + 0x98))();
    lVar4 = puVar5[3];
    in_stack_00000000 = puVar10;
    unaff_x21 = puVar5;
    unaff_x22 = puVar12;
    if (lVar4 == 0) goto code_r0x02836c1c;
    if (uVar1 < *(uint *)(lVar4 + 0x18)) {
      if (plVar6 != (long *)0x0) {
        uVar3 = (**(code **)(*plVar6 + 0x1b0))
                          (plVar6,*(undefined8 *)(lVar4 + (long)(int)uVar1 * 0x18 + 0x30),puVar10,
                           *(undefined8 *)(*plVar6 + 0x1b8));
        if ((uVar3 & 1) == 0) {
          return 0;
        }
        return 1;
      }
      goto code_r0x02836c1c;
    }
  }
  auVar19._8_8_ = in_stack_00000000;
  auVar19._0_8_ = unaff_x20;
  uVar7 = func_0x010ec670();
  auVar18 = func_0x010ec614(uVar7,0);
  lVar4 = auVar18._0_8_;
  puStack_38 = &UNK_02836c2c;
  puVar12 = puVar11;
  puVar10 = puVar13;
  puStack_40 = auStack_6 + -10;
  if (lVar4 != 0) {
    puVar12 = *(undefined8 **)(*(long *)(puVar13[3] + 0xc0) + 0x88);
    uVar1 = (*(code *)*puVar12)();
    if ((int)uVar1 < 0) {
      return 0;
    }
    unaff_x23 = (ulong)uVar1;
    plVar6 = (long *)(*(code *)**(undefined8 **)(*(long *)(puVar13[3] + 0xc0) + 0x98))();
    lVar15 = *(long *)(lVar4 + 0x18);
    unaff_x21 = puVar13;
    unaff_x22 = puVar11;
    auVar19 = auVar18;
    if (lVar15 != 0) {
      if (*(uint *)(lVar15 + 0x18) <= uVar1) goto code_r0x02836cfc;
      if (plVar6 != (long *)0x0) {
        uVar3 = (**(code **)(*plVar6 + 0x1b0))
                          (plVar6,*(undefined8 *)(lVar15 + (long)(int)uVar1 * 0x18 + 0x30),puVar11,
                           *(undefined8 *)(*plVar6 + 0x1b8));
        if ((uVar3 & 1) == 0) {
          return 0;
        }
        (*(code *)**(undefined8 **)(*(long *)(puVar13[3] + 0xc0) + 0xb0))(lVar4,auVar18._8_8_);
        return 1;
      }
    }
  }
  func_0x010ec648();
code_r0x02836cfc:
  uVar9 = auVar19._8_8_;
  uVar2 = auVar19._0_8_;
  uVar7 = func_0x010ec670();
  uVar8 = func_0x010ec614(uVar7,0);
  puStack_78 = &UNK_02836d08;
  pppuStack_a0 = &ppuStack_80;
  uVar3 = uVar8;
  if (0 < *(int *)(uVar8 + 0x20)) {
    lVar4 = *(long *)(uVar8 + 0x10);
    uStack_90 = uVar9;
    ppuStack_80 = &puStack_40;
    if (lVar4 != 0) {
      uVar3 = 0;
      do {
        if ((long)(int)*(uint *)(lVar4 + 0x18) <= (long)uVar3) goto code_r0x02836d60;
        if (*(uint *)(lVar4 + 0x18) <= uVar3) {
          uVar7 = func_0x010ec670();
          lVar4 = func_0x010ec614(uVar7,0);
          puStack_98 = &UNK_02836da0;
          if (lVar4 != 0) {
            uVar3 = (*(code *)**(undefined8 **)(*(long *)(puVar12[3] + 0xc0) + 0x88))();
            return (ulong)((uint)(uVar3 >> 0x1f) & 1 ^ 1);
          }
          auVar19 = func_0x010ec648();
          lVar4 = auVar19._0_8_;
          puStack_a8 = &UNK_02836dd4;
          uStack_e0 = unaff_x23;
          puStack_d0 = unaff_x22;
          puStack_c8 = unaff_x21;
          uStack_c0 = uVar2;
          uStack_b8 = uVar8;
          if (auVar19._8_8_ == (undefined8 *)0x0) {
            if (*(int *)(lVar4 + 0x20) < 1) {
              return 0;
            }
            lVar15 = *(long *)(lVar4 + 0x18);
            puStack_b0 = (undefined1 *)&pppuStack_a0;
            if (lVar15 != 0) {
              uVar3 = 0;
              plVar6 = (long *)(lVar15 + 0x30);
              while (puStack_b0 = (undefined1 *)&pppuStack_a0, uVar3 < *(uint *)(lVar15 + 0x18)) {
                if ((-1 < (int)plVar6[-2]) && (*plVar6 == 0)) {
                  return 1;
                }
                uVar3 = uVar3 + 1;
                plVar6 = plVar6 + 3;
                if ((long)*(int *)(lVar4 + 0x20) <= (long)uVar3) {
                  return 0;
                }
              }
              goto code_r0x02836ee8;
            }
            goto code_r0x02836ee4;
          }
          puStack_b0 = (undefined1 *)&pppuStack_a0;
          plVar6 = (long *)(*(code *)**(undefined8 **)(*(long *)(puVar12[3] + 0xc0) + 0x98))();
          iVar14 = *(int *)(lVar4 + 0x20);
          if (iVar14 < 1) {
            return 0;
          }
          lVar15 = 0;
          uVar3 = 0;
          goto code_r0x02836e20;
        }
        *(undefined4 *)(lVar4 + uVar3 * 4 + 0x20) = 0xffffffff;
        lVar4 = *(long *)(uVar8 + 0x10);
        uVar3 = uVar3 + 1;
      } while (lVar4 != 0);
    }
    func_0x010ec648();
code_r0x02836d60:
    uVar3 = func_0x020f2b50(*(undefined8 *)(uVar8 + 0x18),0,*(undefined4 *)(uVar8 + 0x20),0);
    *(undefined8 *)(uVar8 + 0x28) = 0xffffffff;
    *(undefined4 *)(uVar8 + 0x20) = 0;
    *(int *)(uVar8 + 0x24) = *(int *)(uVar8 + 0x24) + 1;
  }
  return uVar3;
code_r0x02836e20:
  lVar16 = *(long *)(lVar4 + 0x18);
  if (lVar16 == 0) goto code_r0x02836ee4;
  if (*(uint *)(lVar16 + 0x18) <= uVar3) goto code_r0x02836ee8;
  if (-1 < *(int *)(lVar16 + lVar15 + 0x20)) {
    if (plVar6 == (long *)0x0) goto code_r0x02836ee4;
    puVar10 = *(undefined8 **)(*plVar6 + 0x1b8);
    puVar12 = auVar19._8_8_;
    uVar8 = (**(code **)(*plVar6 + 0x1b0))(plVar6,*(undefined8 *)(lVar16 + lVar15 + 0x30));
    if ((uVar8 & 1) != 0) {
      return 1;
    }
    iVar14 = *(int *)(lVar4 + 0x20);
  }
  uVar3 = uVar3 + 1;
  lVar15 = lVar15 + 0x18;
  if ((long)iVar14 <= (long)uVar3) {
    return 0;
  }
  goto code_r0x02836e20;
code_r0x02836ee4:
  func_0x010ec648();
code_r0x02836ee8:
  uVar7 = func_0x010ec670();
  auVar19 = func_0x010ec614(uVar7,0);
  lVar15 = auVar19._8_8_;
  lVar4 = auVar19._0_8_;
  puStack_e8 = &UNK_02836ef4;
  uVar3 = (ulong)puVar12 & 0xffffffff;
  uVar1 = (uint)puVar12;
  ppuStack_f0 = &puStack_b0;
  if ((bRam0000000003d7db46 & 1) == 0) {
    func_0x010ec578(0x3270);
    bRam0000000003d7db46 = 1;
  }
  if (lVar15 != 0) {
    if (((int)uVar1 < 0) || (*(int *)(lVar15 + 0x18) < (int)uVar1)) {
code_r0x02837024:
      uStack_140 = CONCAT44(uStack_140._4_4_,uVar1);
      uVar7 = func_0x010ec634(_DAT_03de08a8,&uStack_140);
      uVar9 = func_0x010ec640(_DAT_03de0000);
      func_0x020f1df8(uVar9,_DAT_03deea38,uVar7,_DAT_03dd5760,0);
      func_0x010ec614(uVar9,_DAT_03dd0ce0);
    }
    else if (lVar4 != 0) {
      uVar8 = (*(code *)**(undefined8 **)(*(long *)(puVar10[3] + 0xc0) + 0xc0))(lVar4);
      if ((int)(*(int *)(lVar15 + 0x18) - uVar1) < (int)uVar8) {
        uVar7 = func_0x010ec640(_DAT_03dcad90);
        func_0x020eb87c(uVar7,_DAT_03dc4c00,0);
        goto code_r0x028370e8;
      }
      iVar14 = *(int *)(lVar4 + 0x20);
      if (iVar14 < 1) {
        return uVar8;
      }
      lVar4 = *(long *)(lVar4 + 0x18);
      if (lVar4 != 0) {
        uVar17 = 0;
        puVar12 = (undefined8 *)(lVar4 + 0x30);
        while (uVar1 = (uint)uVar3, uVar17 < *(uint *)(lVar4 + 0x18)) {
          if (-1 < *(int *)(puVar12 + -2)) {
            uStack_140 = 0;
            uStack_138 = 0;
            uVar8 = func_0x01aa1664(&uStack_140,puVar12[-1],*puVar12,
                                    *(undefined8 *)(*(long *)(puVar10[3] + 0xc0) + 0xd0));
            if (*(uint *)(lVar15 + 0x18) <= uVar1) break;
            lVar16 = lVar15 + (long)(int)uVar1 * 0x10;
            uVar3 = (ulong)(uVar1 + 1);
            *(undefined8 *)(lVar16 + 0x28) = uStack_138;
            *(undefined8 *)(lVar16 + 0x20) = uStack_140;
          }
          uVar17 = uVar17 + 1;
          puVar12 = puVar12 + 3;
          if ((long)iVar14 <= (long)uVar17) {
            return uVar8;
          }
        }
        uVar7 = func_0x010ec670();
        func_0x010ec614(uVar7,0);
        goto code_r0x02837024;
      }
    }
    func_0x010ec648();
  }
  uVar7 = func_0x010ec640(_DAT_03dde620);
  func_0x020eafec(uVar7,_DAT_03df75a8,0);
code_r0x028370e8:
  auVar19 = func_0x010ec614(uVar7,_DAT_03dd0ce0);
  uStack_168 = 0;
  puStack_148 = &UNK_028370fc;
  uStack_170 = 0;
  uStack_178 = 0;
  uStack_180 = 0;
  uStack_188 = 0;
  uStack_160 = uVar7;
  pppuStack_150 = &ppuStack_f0;
  uVar3 = func_0x01ad5e5c(&uStack_188,auVar19._0_8_,2,
                          *(undefined8 *)(*(long *)(*(long *)(auVar19._8_8_ + 0x18) + 0xc0) + 0xe0))
  ;
  extraout_x8[4] = uStack_168;
  extraout_x8[1] = uStack_180;
  *extraout_x8 = uStack_188;
  extraout_x8[3] = uStack_170;
  extraout_x8[2] = uStack_178;
  return uVar3;
}



// ===== TacticInfo$$.ctor @ 0x125d4ec =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long TacticInfo___ctor(long param_1,undefined8 param_2,undefined8 param_3)

{
  long lVar1;
  undefined8 extraout_x1;
  undefined8 extraout_x1_00;
  undefined8 uVar2;
  undefined8 unaff_x19;
  undefined8 unaff_x20;
  undefined8 unaff_x21;
  
  func_0x013993fc();
  if (param_1 != 0) {
    *(undefined8 *)(param_1 + 0x20) = unaff_x19;
    *(undefined8 *)(param_1 + 0x28) = unaff_x21;
    *(undefined8 *)(param_1 + 0x30) = unaff_x20;
    return param_1;
  }
  func_0x010ec648();
  if ((bRam0000000003d7027f & 1) == 0) {
    func_0x010ec578(0x765c);
    bRam0000000003d7027f = 1;
  }
  lVar1 = func_0x010ec640(_DAT_03deaa18);
  uVar2 = 0;
  func_0x01398930(lVar1,0);
  if (lVar1 != 0) {
    *(undefined8 *)(lVar1 + 0x20) = extraout_x1;
    *(undefined8 *)(lVar1 + 0x28) = param_3;
    return lVar1;
  }
  func_0x010ec648();
  if ((bRam0000000003d70280 & 1) == 0) {
    func_0x010ec578(0x765f);
    bRam0000000003d70280 = 1;
  }
  lVar1 = func_0x010ec640(_DAT_03de3618);
  func_0x01398ac0(lVar1,0,0);
  if (lVar1 != 0) {
    *(undefined8 *)(lVar1 + 0x20) = extraout_x1_00;
    *(undefined8 *)(lVar1 + 0x28) = uVar2;
    return lVar1;
  }
  func_0x010ec648();
  if ((bRam0000000003d70281 & 1) == 0) {
    func_0x010ec578(0x7654);
    bRam0000000003d70281 = 1;
  }
  uVar2 = _DAT_03dfc4b8;
  if (pcRam0000000003d7a8e0 == (code *)0x0) {
    pcRam0000000003d7a8e0 = (code *)func_0x010ec52c(&UNK_02fa609d);
  }
                    /* WARNING: Could not recover jumptable at 0x02406704. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  lVar1 = (*pcRam0000000003d7a8e0)(uVar2);
  return lVar1;
}



// ===== LiveMatchTacticTeamInfo$$.ctor @ 0x153b424 =====

void LiveMatchTacticTeamInfo___ctor(void)

{
  code *pcVar1;
  
                    /* WARNING: Does not return */
  pcVar1 = (code *)UndefinedInstructionException(0,0x153b424);
  (*pcVar1)();
}



