"use client"

import Link from "next/link"
import Image from "next/image"
import { Card, CardContent } from "@/components/ui/card"
import useSWR from "swr"
import { getCategories } from "@/lib/api"
import { Skeleton } from "@/components/ui/skeleton"

export function CategoriesSection() {
  const { data, isLoading } = useSWR("categories", async () => {
    const response = await getCategories()
    return response.data
  })

  if (isLoading) {
    return (
      <section className="py-16">
        <div className="container mx-auto px-4">
          <h2 className="font-serif text-3xl font-bold text-center mb-8">Shop by Category</h2>
          <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
            {Array.from({ length: 6 }).map((_, i) => (
              <Skeleton key={i} className="aspect-square rounded-xl" />
            ))}
          </div>
        </div>
      </section>
    )
  }

  const categories = data || []

  return (
    <section className="py-16">
      <div className="container mx-auto px-4">
        <h2 className="font-serif text-3xl font-bold text-center mb-2">Shop by Category</h2>
        <p className="text-muted-foreground text-center mb-8">Browse our wide range of product categories</p>
        <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
          {categories.map((category) => (
            <Link key={category.id} href={`/products?categoryId=${category.id}`}>
              <Card className="group overflow-hidden border-0 shadow-sm hover:shadow-lg transition-all duration-300">
                <div className="relative aspect-square overflow-hidden">
                  <Image
                    src={category.imageUrl || `/placeholder.svg?height=200&width=200&query=${category.name} products`}
                    alt={category.name}
                    fill
                    className="object-cover group-hover:scale-110 transition-transform duration-500"
                  />
                  <div className="absolute inset-0 bg-foreground/40 group-hover:bg-foreground/50 transition-colors" />
                  <CardContent className="absolute inset-0 flex flex-col items-center justify-center text-background p-4">
                    <h3 className="font-semibold text-center">{category.name}</h3>
                    <p className="text-xs opacity-80">{category.productCount} items</p>
                  </CardContent>
                </div>
              </Card>
            </Link>
          ))}
        </div>
      </div>
    </section>
  )
}
