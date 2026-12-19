<script setup>
import { cn } from '@/lib/utils'
defineProps({ modelValue: { type: [String, Number], default: '' }, class: { type: null, default: '' } })
defineEmits(['update:modelValue'])
</script><template><input :value="modelValue" :class="cn('flex h-10 w-full rounded-lg border border-slate-200 bg-white px-3 py-2 text-sm text-slate-900 shadow-sm outline-none placeholder:text-slate-400 focus-visible:border-emerald-600 focus-visible:ring-2 focus-visible:ring-emerald-100 disabled:opacity-50', $props.class)" @input="$emit('update:modelValue', $event.target.value)"></template>