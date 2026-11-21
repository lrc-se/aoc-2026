section .text

global PartOne
export PartOne
global PartTwo
export PartTwo

SIZE equ 4

PartOne:
        xor             eax, eax
        mov             r8d, ecx
        and             r8d, 7
        shr             ecx, 3
        jz              .rest
        vmovdqa         ymm0, [rdx]
        add             rdx, SIZE*8
        dec             ecx
        jz              .reduce
.loop:
        vmovdqa         ymm1, [rdx]
        vpaddd          ymm0, ymm0, ymm1
        add             rdx, SIZE*8
        dec             ecx
        jnz             .loop
.reduce:
        vextracti128    xmm1, ymm0, 1
        vpaddd          xmm0, xmm0, xmm1
        vpsrldq         xmm1, xmm0, 8
        vpaddd          xmm0, xmm0, xmm1
        vpsrldq         xmm1, xmm0, 4
        vpaddd          xmm0, xmm0, xmm1
        vmovd           eax, xmm0
.rest:
        test            r8d, r8d
        jz              .end
.rest_loop:
        add             eax, [rdx]
        add             rdx, SIZE
        dec             r8d
        jnz             .rest_loop
.end:
        ret

PartTwo:
        mov             eax, 0x7fffffff
        mov             r9d, 0x80000000
        mov             r8d, ecx
        and             r8d, 7
        shr             ecx, 3
        jz              .rest
        vmovdqa         ymm0, [rdx]
        vmovdqa         ymm1, ymm0
        add             rdx, SIZE*8
        dec             ecx
        jz              .reduce
.loop:
        vmovdqa         ymm2, [rdx]
        vpminsd         ymm0, ymm0, ymm2
        vpmaxsd         ymm1, ymm1, ymm2
        add             rdx, SIZE*8
        dec             ecx
        jnz             .loop
.reduce:
        vextracti128    xmm2, ymm0, 1
        vextracti128    xmm3, ymm1, 1
        vpminsd         xmm0, xmm0, xmm2
        vpmaxsd         xmm1, xmm1, xmm3
        vpsrldq         xmm2, xmm0, 8
        vpsrldq         xmm3, xmm1, 8
        vpminsd         xmm0, xmm0, xmm2
        vpmaxsd         xmm1, xmm1, xmm3
        vpsrldq         xmm2, xmm0, 4
        vpsrldq         xmm3, xmm1, 4
        vpminsd         xmm0, xmm0, xmm2
        vpmaxsd         xmm1, xmm1, xmm3
        vmovd           eax, xmm0
        vmovd           r9d, xmm1
.rest:
        test            r8d, r8d
        jz              .end
.rest_loop:
        mov             ecx, [rdx]
        cmp             ecx, eax
        cmovl           eax, ecx
        cmp             ecx, r9d
        cmovg           r9d, ecx
        add             rdx, SIZE
        dec             r8d
        jnz             .rest_loop
.end:
        cdqe
        movsxd          r9, r9d
        imul            r9
        ret
