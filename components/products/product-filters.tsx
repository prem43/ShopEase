"use client"

import { Label } from "@/components/ui/label"
import { Checkbox } from "@/components/ui/checkbox"
import { Slider } from "@/components/ui/slider"
import { Button } from "@/components/ui/button"
import type { Category } from "@/lib/api"

interface ProductFiltersProps {
  categories: Category[]
  filters: {
    categoryId?: number
    minPrice?: number
    maxPrice?: number
  }
  onFilterChange: (filters: Partial<ProductFiltersProps["filters"]>) => void
}

export function ProductFilters({ categories, filters, onFilterChange }: ProductFiltersProps) {
  const priceRange = [filters.minPrice || 0, filters.maxPrice || 1000]

  return (
    <div className="space-y-6">
      {/* Categories */}
      <div>
        <h3 className="font-semibold mb-3">Categories</h3>
        <div className="space-y-2">
          <div className="flex items-center space-x-2">
            <Checkbox
              id="all-categories"
              checked={!filters.categoryId}
              onCheckedChange={() => onFilterChange({ categoryId: undefined })}
            />
            <Label htmlFor="all-categories" className="text-sm font-normal cursor-pointer">
              All Categories
            </Label>
          </div>
          {categories.map((category) => (
            <div key={category.id} className="flex items-center space-x-2">
              <Checkbox
                id={`category-${category.id}`}
                checked={filters.categoryId === category.id}
                onCheckedChange={(checked) => onFilterChange({ categoryId: checked ? category.id : undefined })}
              />
              <Label htmlFor={`category-${category.id}`} className="text-sm font-normal cursor-pointer">
                {category.name}
                <span className="text-muted-foreground ml-1">({category.productCount})</span>
              </Label>
            </div>
          ))}
        </div>
      </div>

      {/* Price Range */}
      <div>
        <h3 className="font-semibold mb-3">Price Range</h3>
        <Slider
          value={priceRange}
          min={0}
          max={1000}
          step={10}
          onValueChange={([min, max]) => onFilterChange({ minPrice: min, maxPrice: max })}
          className="mb-2"
        />
        <div className="flex justify-between text-sm text-muted-foreground">
          <span>${priceRange[0]}</span>
          <span>${priceRange[1]}</span>
        </div>
      </div>

      {/* Clear Filters */}
      <Button
        variant="outline"
        className="w-full bg-transparent"
        onClick={() => onFilterChange({ categoryId: undefined, minPrice: undefined, maxPrice: undefined })}
      >
        Clear All Filters
      </Button>
    </div>
  )
}
