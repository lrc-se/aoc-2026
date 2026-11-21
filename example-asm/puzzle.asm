section .text

global PartOne
export PartOne
global PartTwo
export PartTwo

SIZE equ 4

PartOne:
        xor     eax, eax
        shr     ecx, 1
        setc    r8b
        jz      .rest
.loop:
        mov     r9, [rdx]
        add     eax, r9d
        sar     r9, 32
        add     eax, r9d
        add     rdx, SIZE*2
        dec     ecx
        jnz     .loop
.rest:
        test    r8b, 1
        jz      .end
        add     eax, [rdx]
.end:
        ret

PartTwo:
        mov     eax, 0x7fffffff
        mov     r9d, 0x80000000
        shr     ecx, 1
        setc    r8b
        jz      .rest
.loop:
        mov     r10, [rdx]
        cmp     r10d, eax
        cmovl   eax, r10d
        cmp     r10d, r9d
        cmovg   r9d, r10d
        sar     r10, 32
        cmp     r10d, eax
        cmovl   eax, r10d
        cmp     r10d, r9d
        cmovg   r9d, r10d
        add     rdx, SIZE*2
        dec     ecx
        jnz     .loop
.rest:
        test    r8b, r8b
        jz      .end
        mov     r10d, [rdx]
        cmp     r10d, eax
        cmovl   eax, r10d
        cmp     r10d, r9d
        cmovg   r9d, r10d
.end:
        cdqe
        movsxd  r9, r9d
        imul    r9
        ret
