"use client"

import Link from "next/link"
import useSWR from "swr"
import { Button } from "@/components/ui/button"
import { ProductGrid } from "@/components/products/product-grid"
import { getFeaturedProducts } from "@/lib/api"
import { Skeleton } from "@/components/ui/skeleton"
import { ArrowRight } from "lucide-react"

export function FeaturedProducts() {
  const { data, isLoading } = useSWR("featured-products", async () => {
    const response = await getFeaturedProducts()
    return response.data
  })

  if (isLoading) {
    return (
      <section className="py-16 bg-muted/30">
        <div className="container mx-auto px-4">
          <h2 className="font-serif text-3xl font-bold text-center mb-8">Featured Products</h2>
          <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
            {Array.from({ length: 8 }).map((_, i) => (
              <div key={i} className="space-y-3">
                <Skeleton className="aspect-square rounded-xl" />
                <Skeleton className="h-4 w-3/4" />
                <Skeleton className="h-4 w-1/2" />
              </div>
            ))}
          </div>
        </div>
      </section>
    )
  }

  const products = data || []

  return (
    <section className="py-16 bg-muted/30">
      <div className="container mx-auto px-4">
        <div className="flex items-center justify-between mb-8">
          <div>
            <h2 className="font-serif text-3xl font-bold">Featured Products</h2>
            <p className="text-muted-foreground mt-1">Handpicked products just for you</p>
          </div>
          <Button variant="ghost" asChild>
            <Link href="/products">
              View All <ArrowRight className="ml-2 h-4 w-4" />
            </Link>
          </Button>
        </div>
        <ProductGrid products={products} />
      </div>
    </section>
  )
}
