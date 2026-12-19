<script setup>
import { computed } from 'vue'
import { cva } from 'class-variance-authority'
import { cn } from '@/lib/utils'
const props = defineProps({ variant: { type: String, default: 'default' }, size: { type: String, default: 'default' }, class: { type: null, default: '' } })
const styles = cva('inline-flex items-center justify-center gap-2 whitespace-nowrap rounded-lg text-sm font-semibold transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-emerald-600 focus-visible:ring-offset-2 disabled:pointer-events-none disabled:opacity-50', { variants: { variant: { default: 'bg-emerald-800 text-white hover:bg-emerald-900', outline: 'border border-slate-200 bg-white text-slate-700 hover:bg-slate-50', ghost: 'text-slate-500 hover:bg-slate-100 hover:text-slate-900', destructive: 'bg-red-700 text-white hover:bg-red-800' }, size: { default: 'h-10 px-4', icon: 'h-9 w-9', sm: 'h-9 px-3' } } })
const classes = computed(() => cn(styles({ variant: props.variant, size: props.size }), props.class))
</script><template><button :class="classes"><slot /></button></template>