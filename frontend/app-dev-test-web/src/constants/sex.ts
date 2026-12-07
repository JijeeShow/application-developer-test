import type { Component } from 'vue'
import { Mars, Venus } from '@lucide/vue'

// Sex options for radio / select.
// color: any CSS color, used for the option when it is selected
export const SEX_OPTIONS: { value: string; label: string; icon: Component; color: string }[] = [
  { value: 'M', label: 'Male', icon: Mars, color: '#3b82f6' }, // blue
  { value: 'F', label: 'Female', icon: Venus, color: '#ec4899' }, // pink
]
